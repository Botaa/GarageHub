using GarageHub.Application.Dashboard;
using GarageHub.Domain.WorkOrders;

namespace GarageHub.Application.Tests;

public sealed class DashboardServiceTests
{
    [Fact]
    public async Task Mechanic_dashboard_is_scoped_to_the_current_user()
    {
        var repository = new CapturingDashboardRepository();
        var userId = Guid.NewGuid();

        await new DashboardService(repository).GetAsync(userId, "Mechanic", CancellationToken.None);

        Assert.Equal(userId, repository.MechanicId);
        Assert.False(repository.IncludeSchedule);
        Assert.False(repository.IncludeFinancials);
    }

    [Theory]
    [InlineData("Admin")]
    [InlineData("Manager")]
    public async Task Management_dashboard_includes_financials_and_schedule(string role)
    {
        var repository = new CapturingDashboardRepository();

        var response = await new DashboardService(repository).GetAsync(Guid.NewGuid(), role, CancellationToken.None);

        Assert.Null(repository.MechanicId);
        Assert.True(repository.IncludeSchedule);
        Assert.True(repository.IncludeFinancials);
        Assert.Equal(125000, response.Summary.MonthlyRevenue);
        Assert.Equal("InRepair", response.WorkOrdersByStatus.Single().Status);
        Assert.True(repository.TomorrowStartUtc > repository.TodayStartUtc);
    }

    private sealed class CapturingDashboardRepository : IDashboardRepository
    {
        public Guid? MechanicId { get; private set; }
        public bool IncludeSchedule { get; private set; }
        public bool IncludeFinancials { get; private set; }
        public DateTime TodayStartUtc { get; private set; }
        public DateTime TomorrowStartUtc { get; private set; }

        public Task<DashboardSnapshot> GetAsync(
            Guid? mechanicId,
            bool includeSchedule,
            bool includeFinancials,
            DateTime nowUtc,
            DateTime todayStartUtc,
            DateTime tomorrowStartUtc,
            DateTime monthStartUtc,
            CancellationToken cancellationToken)
        {
            MechanicId = mechanicId;
            IncludeSchedule = includeSchedule;
            IncludeFinancials = includeFinancials;
            TodayStartUtc = todayStartUtc;
            TomorrowStartUtc = tomorrowStartUtc;
            return Task.FromResult(new DashboardSnapshot(
                3,
                4,
                1,
                2,
                includeFinancials ? 125000 : null,
                [(WorkOrderStatus.InRepair, 2)],
                [],
                [],
                []));
        }
    }
}
