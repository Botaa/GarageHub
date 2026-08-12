using FluentValidation;
using GarageHub.Application.Common.Caching;
using GarageHub.Application.Common.Exceptions;
using GarageHub.Contracts.Common;
using GarageHub.Contracts.Customers;
using GarageHub.Domain.Customers;

namespace GarageHub.Application.Customers;

internal sealed class CustomerService(
    ICustomerRepository repository,
    ICacheService cache,
    IValidator<CreateCustomerRequest> createValidator,
    IValidator<UpdateCustomerRequest> updateValidator) : ICustomerService
{
    public async Task<PagedResponse<CustomerListItemResponse>> GetPageAsync(
        int page,
        int pageSize,
        string? search,
        CancellationToken cancellationToken)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 100);

        var version = await CachePolicy.GetVersionAsync(cache, CacheKeys.CustomerListVersion, cancellationToken);
        var key = CacheKeys.CustomerPage(version, page, pageSize, search);
        return await cache.GetOrCreateAsync(
            key,
            token => LoadPageAsync(page, pageSize, search, token),
            CachePolicy.CustomerListExpiration,
            cancellationToken);
    }

    public async Task<CustomerResponse> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var customer = await GetRequiredCustomerAsync(id, cancellationToken);
        return Map(customer);
    }

    public async Task<Guid> CreateAsync(
        CreateCustomerRequest request,
        CancellationToken cancellationToken)
    {
        await ValidateAsync(createValidator, request, cancellationToken);

        var customer = Customer.Create(
            request.FirstName,
            request.LastName,
            request.Email,
            request.PhoneNumber,
            request.AddressLine,
            request.City,
            request.PostalCode,
            request.Notes);

        await repository.AddAsync(customer, cancellationToken);
        await repository.SaveChangesAsync(cancellationToken);
        await cache.RemoveAsync(CacheKeys.CustomerListVersion, cancellationToken);
        return customer.Id;
    }

    public async Task UpdateAsync(
        Guid id,
        UpdateCustomerRequest request,
        CancellationToken cancellationToken)
    {
        await ValidateAsync(updateValidator, request, cancellationToken);
        var customer = await GetRequiredCustomerAsync(id, cancellationToken);

        customer.Update(
            request.FirstName,
            request.LastName,
            request.Email,
            request.PhoneNumber,
            request.AddressLine,
            request.City,
            request.PostalCode,
            request.Notes);

        await repository.SaveChangesAsync(cancellationToken);
        await cache.RemoveAsync(CacheKeys.CustomerListVersion, cancellationToken);
    }

    public async Task ArchiveAsync(Guid id, CancellationToken cancellationToken)
    {
        var customer = await GetRequiredCustomerAsync(id, cancellationToken);
        customer.Archive();
        await repository.SaveChangesAsync(cancellationToken);
        await cache.RemoveAsync(CacheKeys.CustomerListVersion, cancellationToken);
    }

    private async Task<PagedResponse<CustomerListItemResponse>> LoadPageAsync(
        int page,
        int pageSize,
        string? search,
        CancellationToken cancellationToken)
    {
        var (items, totalCount) = await repository.GetPageAsync(page, pageSize, search, cancellationToken);
        var responses = items.Select(customer => new CustomerListItemResponse(
            customer.Id,
            customer.FirstName,
            customer.LastName,
            customer.Email,
            customer.PhoneNumber,
            customer.Vehicles.Count)).ToArray();

        return new PagedResponse<CustomerListItemResponse>(
            responses,
            page,
            pageSize,
            totalCount,
            (int)Math.Ceiling(totalCount / (double)pageSize));
    }

    private async Task<Customer> GetRequiredCustomerAsync(
        Guid id,
        CancellationToken cancellationToken)
    {
        return await repository.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException($"Customer '{id}' was not found.");
    }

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

    private static CustomerResponse Map(Customer customer) => new(
        customer.Id,
        customer.FirstName,
        customer.LastName,
        customer.Email,
        customer.PhoneNumber,
        customer.AddressLine,
        customer.City,
        customer.PostalCode,
        customer.Notes,
        customer.CreatedAt,
        customer.UpdatedAt);
}
