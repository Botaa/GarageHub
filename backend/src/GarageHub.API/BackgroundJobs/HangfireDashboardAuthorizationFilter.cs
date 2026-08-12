using Hangfire.Dashboard;

namespace GarageHub.API.BackgroundJobs;

internal sealed class HangfireDashboardAuthorizationFilter : IDashboardAuthorizationFilter
{
    public bool Authorize(DashboardContext context) => context.GetHttpContext().User.IsInRole("Admin");
}
