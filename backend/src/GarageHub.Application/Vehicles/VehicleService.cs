using FluentValidation;
using GarageHub.Application.Common.Caching;
using GarageHub.Application.Common.Exceptions;
using GarageHub.Application.Customers;
using GarageHub.Contracts.Common;
using GarageHub.Contracts.Vehicles;
using GarageHub.Domain.Vehicles;

namespace GarageHub.Application.Vehicles;

internal sealed class VehicleService(
    IVehicleRepository repository,
    ICustomerRepository customerRepository,
    ICacheService cache,
    IValidator<CreateVehicleRequest> createValidator,
    IValidator<UpdateVehicleRequest> updateValidator) : IVehicleService
{
    public async Task<PagedResponse<VehicleListItemResponse>> GetPageAsync(
        int page,
        int pageSize,
        string? search,
        Guid? customerId,
        CancellationToken cancellationToken)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 100);
        var (items, totalCount) = await repository.GetPageAsync(
            page, pageSize, search, customerId, cancellationToken);

        return new PagedResponse<VehicleListItemResponse>(
            items.Select(MapListItem).ToArray(),
            page,
            pageSize,
            totalCount,
            (int)Math.Ceiling(totalCount / (double)pageSize));
    }

    public async Task<VehicleResponse> GetByIdAsync(Guid id, CancellationToken cancellationToken) =>
        Map(await GetRequiredVehicleAsync(id, cancellationToken));

    public async Task<Guid> CreateAsync(
        CreateVehicleRequest request,
        CancellationToken cancellationToken)
    {
        await ValidateAsync(createValidator, request, cancellationToken);
        await EnsureCustomerExistsAsync(request.CustomerId, cancellationToken);
        await EnsureLicensePlateAvailableAsync(request.LicensePlate, null, cancellationToken);

        var vehicle = Vehicle.Create(
            request.CustomerId,
            request.LicensePlate,
            request.Vin,
            request.Make,
            request.Model,
            request.Year,
            request.Mileage,
            request.FuelType,
            request.EngineCode,
            request.Notes);

        await repository.AddAsync(vehicle, cancellationToken);
        await repository.SaveChangesAsync(cancellationToken);
        await cache.RemoveAsync(CacheKeys.CustomerListVersion, cancellationToken);
        return vehicle.Id;
    }

    public async Task UpdateAsync(
        Guid id,
        UpdateVehicleRequest request,
        CancellationToken cancellationToken)
    {
        await ValidateAsync(updateValidator, request, cancellationToken);
        var vehicle = await GetRequiredVehicleAsync(id, cancellationToken);
        await EnsureCustomerExistsAsync(request.CustomerId, cancellationToken);
        await EnsureLicensePlateAvailableAsync(request.LicensePlate, id, cancellationToken);

        vehicle.Update(
            request.CustomerId,
            request.LicensePlate,
            request.Vin,
            request.Make,
            request.Model,
            request.Year,
            request.Mileage,
            request.FuelType,
            request.EngineCode,
            request.Notes);

        await repository.SaveChangesAsync(cancellationToken);
        await cache.RemoveAsync(CacheKeys.CustomerListVersion, cancellationToken);
    }

    public async Task ArchiveAsync(Guid id, CancellationToken cancellationToken)
    {
        var vehicle = await GetRequiredVehicleAsync(id, cancellationToken);
        vehicle.Archive();
        await repository.SaveChangesAsync(cancellationToken);
        await cache.RemoveAsync(CacheKeys.CustomerListVersion, cancellationToken);
    }

    private async Task EnsureCustomerExistsAsync(Guid customerId, CancellationToken cancellationToken)
    {
        if (await customerRepository.GetByIdAsync(customerId, cancellationToken) is null)
        {
            throw new NotFoundException($"Customer '{customerId}' was not found.");
        }
    }

    private async Task EnsureLicensePlateAvailableAsync(
        string licensePlate,
        Guid? excludedVehicleId,
        CancellationToken cancellationToken)
    {
        if (await repository.ActiveLicensePlateExistsAsync(
            licensePlate.Trim().ToUpperInvariant(), excludedVehicleId, cancellationToken))
        {
            throw new ConflictException($"An active vehicle with license plate '{licensePlate.Trim()}' already exists.");
        }
    }

    private async Task<Vehicle> GetRequiredVehicleAsync(Guid id, CancellationToken cancellationToken) =>
        await repository.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException($"Vehicle '{id}' was not found.");

    private static async Task ValidateAsync<T>(
        IValidator<T> validator,
        T model,
        CancellationToken cancellationToken)
    {
        var result = await validator.ValidateAsync(model, cancellationToken);
        if (!result.IsValid)
        {
            throw new RequestValidationException(result.Errors);
        }
    }

    private static VehicleListItemResponse MapListItem(Vehicle vehicle) => new(
        vehicle.Id,
        vehicle.CustomerId,
        $"{vehicle.Customer.LastName} {vehicle.Customer.FirstName}",
        vehicle.LicensePlate,
        vehicle.Make,
        vehicle.Model,
        vehicle.Year,
        vehicle.Mileage,
        vehicle.FuelType);

    private static VehicleResponse Map(Vehicle vehicle) => new(
        vehicle.Id,
        vehicle.CustomerId,
        $"{vehicle.Customer.LastName} {vehicle.Customer.FirstName}",
        vehicle.LicensePlate,
        vehicle.Vin,
        vehicle.Make,
        vehicle.Model,
        vehicle.Year,
        vehicle.Mileage,
        vehicle.FuelType,
        vehicle.EngineCode,
        vehicle.Notes,
        vehicle.CreatedAt,
        vehicle.UpdatedAt);
}
