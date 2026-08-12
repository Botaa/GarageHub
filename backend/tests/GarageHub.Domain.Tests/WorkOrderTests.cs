using GarageHub.Domain.WorkOrders;

namespace GarageHub.Domain.Tests;

public sealed class WorkOrderTests
{
    [Fact]
    public void CreateFromAppointment_starts_open_and_writes_history()
    {
        var userId = Guid.NewGuid();
        var workOrder = Create(userId);

        Assert.Equal(WorkOrderStatus.Open, workOrder.Status);
        var history = Assert.Single(workOrder.StatusHistory);
        Assert.Null(history.FromStatus);
        Assert.Equal(WorkOrderStatus.Open, history.ToStatus);
        Assert.Equal(userId, history.ChangedByUserId);
    }

    [Fact]
    public void Valid_status_changes_are_audited_and_closed_sets_timestamp()
    {
        var userId = Guid.NewGuid();
        var workOrder = Create(userId);

        workOrder.ChangeStatus(WorkOrderStatus.InRepair, userId);
        workOrder.ChangeStatus(WorkOrderStatus.ReadyForPickup, userId);
        workOrder.ChangeStatus(WorkOrderStatus.Closed, userId);

        Assert.Equal(WorkOrderStatus.Closed, workOrder.Status);
        Assert.NotNull(workOrder.ClosedAt);
        Assert.Equal(4, workOrder.StatusHistory.Count);
    }

    [Fact]
    public void Closed_work_order_cannot_be_modified()
    {
        var userId = Guid.NewGuid();
        var workOrder = Create(userId);
        workOrder.ChangeStatus(WorkOrderStatus.InRepair, userId);
        workOrder.ChangeStatus(WorkOrderStatus.ReadyForPickup, userId);
        workOrder.ChangeStatus(WorkOrderStatus.Closed, userId);

        Assert.Throws<InvalidOperationException>(() => workOrder.UpdateDetails(null, "Hiba", null, null, 100, 1, 1, 1));
    }

    [Fact]
    public void Invalid_status_change_is_rejected()
    {
        var workOrder = Create(Guid.NewGuid());
        Assert.Throws<InvalidOperationException>(() => workOrder.ChangeStatus(WorkOrderStatus.Closed, Guid.NewGuid()));
    }

    private static WorkOrder Create(Guid userId) => WorkOrder.CreateFromAppointment(
        "WO-20260810-ABC123", Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), null, "Motorhiba", 120000, userId);
}
