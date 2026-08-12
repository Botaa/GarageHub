using GarageHub.API.Auth;
using GarageHub.Contracts.BackgroundJobs;
using GarageHub.Infrastructure.BackgroundJobs;
using Hangfire;

namespace GarageHub.API.Endpoints;

internal static class BackgroundJobEndpoints
{
    public static IEndpointRouteBuilder MapBackgroundJobEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/api/background-jobs")
            .WithTags("Background jobs")
            .RequireAuthorization(AuthorizationPolicies.AdminOnly);

        group.MapPost("/daily-report", (IBackgroundJobClient jobs) =>
        {
            var id = jobs.Enqueue<DailyReportJob>(job => job.ExecuteAsync());
            return Results.Accepted(value: new EnqueuedBackgroundJobResponse(id));
        });

        group.MapPost("/service-reminders", (IBackgroundJobClient jobs) =>
        {
            var id = jobs.Enqueue<ServiceReminderJob>(job => job.ExecuteAsync());
            return Results.Accepted(value: new EnqueuedBackgroundJobResponse(id));
        });

        group.MapPost("/dashboard-session", (HttpContext context) =>
        {
            var authorization = context.Request.Headers.Authorization.ToString();
            var token = authorization.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase)
                ? authorization["Bearer ".Length..]
                : string.Empty;
            if (string.IsNullOrWhiteSpace(token)) return Results.Unauthorized();
            context.Response.Cookies.Append("garagehub.hangfire", token, new CookieOptions
            {
                HttpOnly = true,
                IsEssential = true,
                SameSite = SameSiteMode.Strict,
                Secure = context.Request.IsHttps,
                MaxAge = TimeSpan.FromMinutes(15),
                Path = "/hangfire",
            });
            return Results.NoContent();
        });

        return endpoints;
    }
}
