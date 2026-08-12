using GarageHub.Domain.Appointments;
using GarageHub.Domain.Common;
using GarageHub.Domain.Customers;
using GarageHub.Domain.Users;
using GarageHub.Domain.Vehicles;

namespace GarageHub.Domain.WorkOrders;

public sealed class WorkOrder : Entity
{
    private readonly List<WorkOrderStatusHistory> _statusHistory = [];
    private readonly List<WorkOrderItem> _items = [];

    private WorkOrder() { }

    private WorkOrder(
        string workOrderNumber,
        Guid customerId,
        Guid vehicleId,
        Guid appointmentId,
        Guid? assignedMechanicId,
        string reportedIssue,
        int? mileageAtService,
        Guid createdByUserId)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(workOrderNumber);
        ArgumentException.ThrowIfNullOrWhiteSpace(reportedIssue);
        if (mileageAtService < 0) throw new ArgumentOutOfRangeException(nameof(mileageAtService));

        WorkOrderNumber = workOrderNumber.Trim();
        CustomerId = customerId;
        VehicleId = vehicleId;
        AppointmentId = appointmentId;
        AssignedMechanicId = assignedMechanicId;
        ReportedIssue = reportedIssue.Trim();
        MileageAtService = mileageAtService;
        CreatedByUserId = createdByUserId;
        Status = WorkOrderStatus.Open;
        CreatedAt = DateTime.UtcNow;
        _statusHistory.Add(WorkOrderStatusHistory.Create(Id, null, Status, createdByUserId));
    }

    public string WorkOrderNumber { get; private set; } = string.Empty;
    public Guid CustomerId { get; private set; }
    public Customer Customer { get; private set; } = null!;
    public Guid VehicleId { get; private set; }
    public Vehicle Vehicle { get; private set; } = null!;
    public Guid AppointmentId { get; private set; }
    public Appointment Appointment { get; private set; } = null!;
    public Guid? AssignedMechanicId { get; private set; }
    public User? AssignedMechanic { get; private set; }
    public Guid CreatedByUserId { get; private set; }
    public User CreatedByUser { get; private set; } = null!;
    public string ReportedIssue { get; private set; } = string.Empty;
    public string? Diagnosis { get; private set; }
    public string? WorkPerformed { get; private set; }
    public WorkOrderStatus Status { get; private set; }
    public int? MileageAtService { get; private set; }
    public decimal LaborHours { get; private set; }
    public decimal LaborRate { get; private set; }
    public decimal LaborTotal => LaborHours * LaborRate;
    public decimal PartsTotal { get; private set; }
    public decimal TotalAmount => LaborTotal + PartsTotal;
    public DateTime CreatedAt { get; private set; }
    public DateTime? ClosedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }
    public IReadOnlyCollection<WorkOrderStatusHistory> StatusHistory => _statusHistory;
    public IReadOnlyCollection<WorkOrderItem> Items => _items;

    public static WorkOrder CreateFromAppointment(
        string workOrderNumber,
        Guid customerId,
        Guid vehicleId,
        Guid appointmentId,
        Guid? assignedMechanicId,
        string reportedIssue,
        int? mileageAtService,
        Guid createdByUserId) =>
        new(workOrderNumber, customerId, vehicleId, appointmentId, assignedMechanicId,
            reportedIssue, mileageAtService, createdByUserId);

    public void UpdateDetails(
        Guid? assignedMechanicId,
        string reportedIssue,
        string? diagnosis,
        string? workPerformed,
        int? mileageAtService,
        decimal laborHours,
        decimal laborRate,
        decimal partsTotal)
    {
        EnsureEditable();
        ArgumentException.ThrowIfNullOrWhiteSpace(reportedIssue);
        if (mileageAtService < 0) throw new ArgumentOutOfRangeException(nameof(mileageAtService));
        if (laborHours < 0) throw new ArgumentOutOfRangeException(nameof(laborHours));
        if (laborRate < 0) throw new ArgumentOutOfRangeException(nameof(laborRate));
        if (partsTotal < 0) throw new ArgumentOutOfRangeException(nameof(partsTotal));

        AssignedMechanicId = assignedMechanicId;
        ReportedIssue = reportedIssue.Trim();
        Diagnosis = Normalize(diagnosis);
        WorkPerformed = Normalize(workPerformed);
        MileageAtService = mileageAtService;
        LaborHours = laborHours;
        LaborRate = laborRate;
        PartsTotal = partsTotal;
        UpdatedAt = DateTime.UtcNow;
    }

    public bool CanChangeStatusTo(WorkOrderStatus nextStatus) => Status switch
    {
        WorkOrderStatus.Open => nextStatus is WorkOrderStatus.InRepair or WorkOrderStatus.WaitingForParts or WorkOrderStatus.Cancelled,
        WorkOrderStatus.WaitingForParts => nextStatus is WorkOrderStatus.InRepair or WorkOrderStatus.Cancelled,
        WorkOrderStatus.InRepair => nextStatus is WorkOrderStatus.WaitingForParts or WorkOrderStatus.ReadyForPickup or WorkOrderStatus.Cancelled,
        WorkOrderStatus.ReadyForPickup => nextStatus is WorkOrderStatus.InRepair or WorkOrderStatus.Closed,
        _ => false,
    };

    public WorkOrderStatusHistory ChangeStatus(WorkOrderStatus nextStatus, Guid changedByUserId)
    {
        EnsureEditable();
        if (!CanChangeStatusTo(nextStatus))
            throw new InvalidOperationException($"Status cannot change from '{Status}' to '{nextStatus}'.");

        var previous = Status;
        Status = nextStatus;
        UpdatedAt = DateTime.UtcNow;
        ClosedAt = nextStatus == WorkOrderStatus.Closed ? UpdatedAt : null;
        var history = WorkOrderStatusHistory.Create(Id, previous, nextStatus, changedByUserId);
        _statusHistory.Add(history);
        return history;
    }

    public WorkOrderItem AddInventoryItem(Guid inventoryItemId, string description, decimal quantity, decimal unitPrice)
    {
        EnsureEditable();
        var item = WorkOrderItem.Create(Id, inventoryItemId, description, quantity, unitPrice);
        _items.Add(item);
        PartsTotal += item.TotalPrice;
        UpdatedAt = DateTime.UtcNow;
        return item;
    }

    private void EnsureEditable()
    {
        if (Status is WorkOrderStatus.Closed or WorkOrderStatus.Cancelled)
            throw new InvalidOperationException("A closed or cancelled work order cannot be modified.");
    }

    private static string? Normalize(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
