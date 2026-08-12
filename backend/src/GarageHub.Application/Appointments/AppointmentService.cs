using FluentValidation;
using GarageHub.Application.Common.Exceptions;
using GarageHub.Application.Vehicles;
using GarageHub.Contracts.Appointments;
using GarageHub.Contracts.Common;
using GarageHub.Domain.Appointments;

namespace GarageHub.Application.Appointments;

internal sealed class AppointmentService(
    IAppointmentRepository repository,
    IVehicleRepository vehicleRepository,
    IValidator<CreateAppointmentRequest> createValidator,
    IValidator<UpdateAppointmentRequest> updateValidator,
    IValidator<ChangeAppointmentStatusRequest> statusValidator) : IAppointmentService
{
    public async Task<PagedResponse<AppointmentResponse>> GetPageAsync(
        int page,
        int pageSize,
        DateTime? from,
        DateTime? until,
        string? status,
        Guid? customerId,
        Guid? vehicleId,
        CancellationToken cancellationToken)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 100);
        AppointmentStatus? parsedStatus = null;
        if (!string.IsNullOrWhiteSpace(status))
        {
            if (!Enum.TryParse<AppointmentStatus>(status, true, out var value))
            {
                throw new ValidationException("The appointment status filter is invalid.");
            }
            parsedStatus = value;
        }

        var (items, totalCount) = await repository.GetPageAsync(
            page, pageSize, from?.ToUniversalTime(), until?.ToUniversalTime(), parsedStatus,
            customerId, vehicleId, cancellationToken);

        return new PagedResponse<AppointmentResponse>(
            items.Select(Map).ToArray(), page, pageSize, totalCount,
            (int)Math.Ceiling(totalCount / (double)pageSize));
    }

    public async Task<AppointmentResponse> GetByIdAsync(Guid id, CancellationToken cancellationToken) =>
        Map(await GetRequiredAsync(id, cancellationToken));

    public async Task<Guid> CreateAsync(
        CreateAppointmentRequest request,
        Guid createdByUserId,
        CancellationToken cancellationToken)
    {
        await ValidateAsync(createValidator, request, cancellationToken);
        await EnsureVehicleBelongsToCustomerAsync(request.VehicleId, request.CustomerId, cancellationToken);

        var appointment = Appointment.Create(
            request.CustomerId,
            request.VehicleId,
            request.ScheduledStart,
            request.EstimatedDurationMinutes,
            request.ProblemDescription,
            request.Notes,
            createdByUserId);

        await repository.AddAsync(appointment, cancellationToken);
        await repository.SaveChangesAsync(cancellationToken);
        return appointment.Id;
    }

    public async Task UpdateAsync(
        Guid id,
        UpdateAppointmentRequest request,
        CancellationToken cancellationToken)
    {
        await ValidateAsync(updateValidator, request, cancellationToken);
        var appointment = await GetRequiredAsync(id, cancellationToken);
        if (appointment.Status is AppointmentStatus.Cancelled or AppointmentStatus.Completed)
        {
            throw new ConflictException("A cancelled or completed appointment cannot be modified.");
        }

        await EnsureVehicleBelongsToCustomerAsync(request.VehicleId, request.CustomerId, cancellationToken);
        appointment.Update(
            request.CustomerId,
            request.VehicleId,
            request.ScheduledStart,
            request.EstimatedDurationMinutes,
            request.ProblemDescription,
            request.Notes);
        await repository.SaveChangesAsync(cancellationToken);
    }

    public async Task ChangeStatusAsync(
        Guid id,
        ChangeAppointmentStatusRequest request,
        CancellationToken cancellationToken)
    {
        await ValidateAsync(statusValidator, request, cancellationToken);
        var appointment = await GetRequiredAsync(id, cancellationToken);
        var nextStatus = Enum.Parse<AppointmentStatus>(request.Status, true);
        if (!appointment.CanChangeStatusTo(nextStatus))
        {
            throw new ConflictException(
                $"Appointment status cannot change from '{appointment.Status}' to '{nextStatus}'.");
        }

        appointment.ChangeStatus(nextStatus);
        await repository.SaveChangesAsync(cancellationToken);
    }

    private async Task EnsureVehicleBelongsToCustomerAsync(
        Guid vehicleId,
        Guid customerId,
        CancellationToken cancellationToken)
    {
        var vehicle = await vehicleRepository.GetByIdAsync(vehicleId, cancellationToken)
            ?? throw new NotFoundException($"Vehicle '{vehicleId}' was not found.");
        if (vehicle.CustomerId != customerId)
        {
            throw new ConflictException("The selected vehicle does not belong to the selected customer.");
        }
    }

    private async Task<Appointment> GetRequiredAsync(Guid id, CancellationToken cancellationToken) =>
        await repository.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException($"Appointment '{id}' was not found.");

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

    private static AppointmentResponse Map(Appointment appointment) => new(
        appointment.Id,
        appointment.CustomerId,
        $"{appointment.Customer.LastName} {appointment.Customer.FirstName}",
        appointment.VehicleId,
        $"{appointment.Vehicle.Make} {appointment.Vehicle.Model}",
        appointment.Vehicle.LicensePlate,
        appointment.ScheduledStart,
        appointment.EstimatedDurationMinutes,
        appointment.ProblemDescription,
        appointment.Status.ToString(),
        appointment.Notes,
        $"{appointment.CreatedByUser.LastName} {appointment.CreatedByUser.FirstName}",
        appointment.CreatedAt,
        appointment.UpdatedAt);
}
