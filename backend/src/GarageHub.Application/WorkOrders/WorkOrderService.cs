using FluentValidation;
using GarageHub.Application.Appointments;
using GarageHub.Application.Auth;
using GarageHub.Application.Common.Exceptions;
using GarageHub.Application.Common.BackgroundJobs;
using GarageHub.Application.Common.Realtime;
using GarageHub.Contracts.Common;
using GarageHub.Contracts.Realtime;
using GarageHub.Contracts.WorkOrders;
using GarageHub.Domain.Appointments;
using GarageHub.Domain.Notifications;
using GarageHub.Domain.Users;
using GarageHub.Domain.WorkOrders;

namespace GarageHub.Application.WorkOrders;

internal sealed class WorkOrderService(
    IWorkOrderRepository repository,
    IAppointmentRepository appointmentRepository,
    IUserRepository userRepository,
    IRealtimeNotifier realtimeNotifier,
    IBackgroundJobScheduler backgroundJobScheduler,
    IValidator<CreateWorkOrderRequest> createValidator,
    IValidator<UpdateWorkOrderRequest> updateValidator,
    IValidator<ChangeWorkOrderStatusRequest> statusValidator) : IWorkOrderService
{
    public async Task<PagedResponse<WorkOrderResponse>> GetPageAsync(
        int page, int pageSize, string? status, Guid? mechanicId, string? search,
        Guid currentUserId, bool isMechanic, CancellationToken cancellationToken)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 100);
        WorkOrderStatus? parsedStatus = null;
        if (!string.IsNullOrWhiteSpace(status))
        {
            if (!Enum.TryParse<WorkOrderStatus>(status, true, out var value))
                throw new ValidationException("The work order status filter is invalid.");
            parsedStatus = value;
        }

        var effectiveMechanicId = isMechanic ? currentUserId : mechanicId;
        var (items, count) = await repository.GetPageAsync(page, pageSize, parsedStatus, effectiveMechanicId, search, cancellationToken);
        return new PagedResponse<WorkOrderResponse>(items.Select(Map).ToArray(), page, pageSize, count,
            (int)Math.Ceiling(count / (double)pageSize));
    }

    public async Task<WorkOrderResponse> GetByIdAsync(Guid id, Guid currentUserId, bool isMechanic, CancellationToken cancellationToken)
    {
        var workOrder = await GetRequiredAsync(id, cancellationToken);
        EnsureAccess(workOrder, currentUserId, isMechanic);
        return Map(workOrder);
    }

    public async Task<IReadOnlyList<WorkOrderMechanicResponse>> GetMechanicsAsync(CancellationToken cancellationToken) =>
        (await userRepository.GetAllAsync(cancellationToken))
            .Where(user => user.Role == UserRole.Mechanic && user.IsActive)
            .Select(user => new WorkOrderMechanicResponse(user.Id, $"{user.LastName} {user.FirstName}"))
            .ToArray();

    public async Task<Guid> CreateFromAppointmentAsync(CreateWorkOrderRequest request, Guid createdByUserId, CancellationToken cancellationToken)
    {
        await ValidateAsync(createValidator, request, cancellationToken);
        if (await repository.ExistsForAppointmentAsync(request.AppointmentId, cancellationToken))
            throw new ConflictException("A work order already exists for this appointment.");

        var appointment = await appointmentRepository.GetByIdAsync(request.AppointmentId, cancellationToken)
            ?? throw new NotFoundException($"Appointment '{request.AppointmentId}' was not found.");
        if (appointment.Status is not (AppointmentStatus.Confirmed or AppointmentStatus.Completed))
            throw new ConflictException("Only a confirmed or completed appointment can be converted to a work order.");

        await EnsureMechanicAsync(request.AssignedMechanicId, cancellationToken);
        var number = $"WO-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid():N}"[..18].ToUpperInvariant();
        var workOrder = WorkOrder.CreateFromAppointment(
            number, appointment.CustomerId, appointment.VehicleId, appointment.Id,
            request.AssignedMechanicId, appointment.ProblemDescription, request.MileageAtService, createdByUserId);
        await repository.AddAsync(workOrder, cancellationToken);
        if (appointment.Status == AppointmentStatus.Confirmed)
            appointment.ChangeStatus(AppointmentStatus.Completed);
        await repository.SaveChangesAsync(cancellationToken);
        await realtimeNotifier.WorkOrderChangedAsync(
            new WorkOrderChangedEvent(workOrder.Id, "Created", workOrder.Status.ToString()), cancellationToken);
        return workOrder.Id;
    }

    public async Task UpdateAsync(Guid id, UpdateWorkOrderRequest request, Guid currentUserId, bool isMechanic, CancellationToken cancellationToken)
    {
        await ValidateAsync(updateValidator, request, cancellationToken);
        await EnsureMechanicAsync(request.AssignedMechanicId, cancellationToken);
        var workOrder = await GetRequiredAsync(id, cancellationToken);
        EnsureAccess(workOrder, currentUserId, isMechanic);
        if (isMechanic && request.AssignedMechanicId != currentUserId)
            throw new ConflictException("A mechanic cannot reassign a work order.");
        try
        {
            workOrder.UpdateDetails(request.AssignedMechanicId, request.ReportedIssue, request.Diagnosis,
                request.WorkPerformed, request.MileageAtService, request.LaborHours, request.LaborRate, request.PartsTotal);
        }
        catch (InvalidOperationException exception)
        {
            throw new ConflictException(exception.Message);
        }
        await repository.SaveChangesAsync(cancellationToken);
        await realtimeNotifier.WorkOrderChangedAsync(
            new WorkOrderChangedEvent(workOrder.Id, "Updated", workOrder.Status.ToString()), cancellationToken);
    }

    public async Task ChangeStatusAsync(Guid id, ChangeWorkOrderStatusRequest request, Guid changedByUserId, bool isMechanic, CancellationToken cancellationToken)
    {
        await ValidateAsync(statusValidator, request, cancellationToken);
        var workOrder = await GetRequiredAsync(id, cancellationToken);
        EnsureAccess(workOrder, changedByUserId, isMechanic);
        var nextStatus = Enum.Parse<WorkOrderStatus>(request.Status, true);
        try
        {
            var history = workOrder.ChangeStatus(nextStatus, changedByUserId);
            await repository.AddStatusHistoryAsync(history, cancellationToken);
        }
        catch (InvalidOperationException exception)
        {
            throw new ConflictException(exception.Message);
        }

        Notification? notification = null;
        if (nextStatus == WorkOrderStatus.ReadyForPickup)
        {
            notification = Notification.WorkOrderReady(workOrder.CustomerId, workOrder.Id, workOrder.WorkOrderNumber);
            await repository.AddNotificationAsync(notification, cancellationToken);
        }
        await repository.SaveChangesAsync(cancellationToken);
        await realtimeNotifier.WorkOrderChangedAsync(
            new WorkOrderChangedEvent(workOrder.Id, "StatusChanged", workOrder.Status.ToString()), cancellationToken);
        if (notification is not null)
        {
            await backgroundJobScheduler.EnqueueNotificationDeliveryAsync(notification.Id, cancellationToken);
            await realtimeNotifier.NotificationCreatedAsync(
                new RealtimeNotificationEvent(
                    notification.WorkOrderId,
                    notification.Title,
                    notification.Message,
                    notification.CreatedAt),
                cancellationToken);
        }
    }

    private async Task EnsureMechanicAsync(Guid? mechanicId, CancellationToken cancellationToken)
    {
        if (!mechanicId.HasValue) return;
        var user = await userRepository.GetByIdAsync(mechanicId.Value, cancellationToken)
            ?? throw new NotFoundException($"User '{mechanicId}' was not found.");
        if (user.Role != UserRole.Mechanic || !user.IsActive)
            throw new ConflictException("The assigned user must be an active mechanic.");
    }

    private async Task<WorkOrder> GetRequiredAsync(Guid id, CancellationToken cancellationToken) =>
        await repository.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException($"Work order '{id}' was not found.");

    private static void EnsureAccess(WorkOrder workOrder, Guid currentUserId, bool isMechanic)
    {
        if (isMechanic && workOrder.AssignedMechanicId != currentUserId)
            throw new NotFoundException($"Work order '{workOrder.Id}' was not found.");
    }

    private static async Task ValidateAsync<T>(IValidator<T> validator, T model, CancellationToken cancellationToken)
    {
        var validation = await validator.ValidateAsync(model, cancellationToken);
        if (!validation.IsValid) throw new RequestValidationException(validation.Errors);
    }

    private static WorkOrderResponse Map(WorkOrder workOrder) => new(
        workOrder.Id, workOrder.WorkOrderNumber, workOrder.CustomerId,
        $"{workOrder.Customer.LastName} {workOrder.Customer.FirstName}", workOrder.VehicleId,
        $"{workOrder.Vehicle.Make} {workOrder.Vehicle.Model}", workOrder.Vehicle.LicensePlate,
        workOrder.AppointmentId, workOrder.AssignedMechanicId,
        workOrder.AssignedMechanic is null ? null : $"{workOrder.AssignedMechanic.LastName} {workOrder.AssignedMechanic.FirstName}",
        workOrder.ReportedIssue, workOrder.Diagnosis, workOrder.WorkPerformed, workOrder.Status.ToString(),
        workOrder.MileageAtService, workOrder.LaborHours, workOrder.LaborRate, workOrder.LaborTotal,
        workOrder.PartsTotal, workOrder.TotalAmount, workOrder.CreatedAt, workOrder.ClosedAt, workOrder.UpdatedAt,
        workOrder.StatusHistory.OrderByDescending(item => item.CreatedAt)
            .Select(item => new WorkOrderStatusHistoryResponse(item.FromStatus?.ToString(), item.ToStatus.ToString(),
                $"{item.ChangedByUser.LastName} {item.ChangedByUser.FirstName}", item.CreatedAt)).ToArray(),
        workOrder.Items.OrderByDescending(item => item.CreatedAt)
            .Select(item => new GarageHub.Contracts.Inventory.WorkOrderItemResponse(item.Id, item.InventoryItemId,
                item.Description, item.Quantity, item.UnitPrice, item.TotalPrice, item.CreatedAt)).ToArray());
}
