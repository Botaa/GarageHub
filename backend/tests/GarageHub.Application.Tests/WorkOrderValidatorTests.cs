using GarageHub.Application.WorkOrders;
using GarageHub.Contracts.WorkOrders;

namespace GarageHub.Application.Tests;

public sealed class WorkOrderValidatorTests
{
    [Fact]
    public async Task Create_requires_appointment_and_non_negative_mileage()
    {
        var validator = new CreateWorkOrderRequestValidator();
        var result = await validator.ValidateAsync(new CreateWorkOrderRequest(Guid.Empty, null, -1));
        Assert.False(result.IsValid);
        Assert.Equal(2, result.Errors.Count);
    }

    [Fact]
    public async Task Update_rejects_empty_issue_and_negative_costs()
    {
        var validator = new UpdateWorkOrderRequestValidator();
        var result = await validator.ValidateAsync(new UpdateWorkOrderRequest(null, "", null, null, null, -1, -1, -1));
        Assert.False(result.IsValid);
        Assert.Equal(4, result.Errors.Count);
    }

    [Theory]
    [InlineData("InRepair", true)]
    [InlineData("ReadyForPickup", true)]
    [InlineData("Unknown", false)]
    public async Task Status_must_be_known(string status, bool expected)
    {
        var validator = new ChangeWorkOrderStatusRequestValidator();
        var result = await validator.ValidateAsync(new ChangeWorkOrderStatusRequest(status));
        Assert.Equal(expected, result.IsValid);
    }
}
