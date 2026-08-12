using GarageHub.Application;
using GarageHub.API.Endpoints;
using GarageHub.API.Errors;
using GarageHub.Infrastructure;
using GarageHub.Infrastructure.Persistence;
using GarageHub.API.Auth;
using GarageHub.Application.Auth;
using GarageHub.Application.Common.Realtime;
using GarageHub.API.Realtime;
using GarageHub.API.BackgroundJobs;
using GarageHub.Application.Common.BackgroundJobs;
using GarageHub.Infrastructure.BackgroundJobs;
using Hangfire;
using Hangfire.PostgreSql;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Security.Claims;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddHealthChecks();
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);
var backgroundJobConnectionString = builder.Configuration.GetConnectionString("Database")
    ?? throw new InvalidOperationException("Connection string 'Database' is not configured.");
builder.Services.AddHangfire(configuration => configuration
    .SetDataCompatibilityLevel(CompatibilityLevel.Version_180)
    .UseSimpleAssemblyNameTypeSerializer()
    .UseRecommendedSerializerSettings()
    .UsePostgreSqlStorage(options => options.UseNpgsqlConnection(backgroundJobConnectionString)));
builder.Services.AddHangfireServer(options => options.WorkerCount = Math.Max(2, Environment.ProcessorCount));
builder.Services.AddSingleton<IBackgroundJobScheduler, HangfireBackgroundJobScheduler>();
var jwtOptions = builder.Configuration.GetSection("Jwt").Get<JwtOptions>()
    ?? throw new InvalidOperationException("JWT configuration is missing.");
if (jwtOptions.Secret.Length < 32)
{
    throw new InvalidOperationException("JWT secret must be at least 32 characters long.");
}

builder.Services.Configure<JwtOptions>(builder.Configuration.GetSection("Jwt"));
builder.Services.AddSingleton<ITokenService, JwtTokenService>();
builder.Services.AddSignalR();
builder.Services.AddSingleton<IRealtimeNotifier, SignalRRealtimeNotifier>();
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwtOptions.Issuer,
            ValidAudience = jwtOptions.Audience,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtOptions.Secret)),
            ClockSkew = TimeSpan.FromSeconds(30),
            RoleClaimType = ClaimTypes.Role,
        };
        options.Events = new JwtBearerEvents
        {
            OnMessageReceived = context =>
            {
                var accessToken = context.Request.Query["access_token"];
                if (!string.IsNullOrEmpty(accessToken) && context.HttpContext.Request.Path.StartsWithSegments("/hubs/staff"))
                    context.Token = accessToken;
                else if (context.HttpContext.Request.Path.StartsWithSegments("/hangfire")
                    && context.Request.Cookies.TryGetValue("garagehub.hangfire", out var dashboardToken))
                    context.Token = dashboardToken;
                return Task.CompletedTask;
            },
        };
    });
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy(AuthorizationPolicies.AdminOnly,
        policy => policy.RequireRole("Admin"));
    options.AddPolicy(AuthorizationPolicies.CustomerAccess,
        policy => policy.RequireRole("Admin", "Manager", "Receptionist"));
    options.AddPolicy(AuthorizationPolicies.VehicleRead,
        policy => policy.RequireRole("Admin", "Manager", "Receptionist", "Mechanic"));
    options.AddPolicy(AuthorizationPolicies.VehicleWrite,
        policy => policy.RequireRole("Admin", "Manager", "Receptionist"));
    options.AddPolicy(AuthorizationPolicies.AppointmentAccess,
        policy => policy.RequireRole("Admin", "Manager", "Receptionist"));
    options.AddPolicy(AuthorizationPolicies.WorkOrderAccess,
        policy => policy.RequireRole("Admin", "Manager", "Receptionist", "Mechanic"));
    options.AddPolicy(AuthorizationPolicies.WorkOrderCreate,
        policy => policy.RequireRole("Admin", "Manager", "Receptionist"));
    options.AddPolicy(AuthorizationPolicies.WorkOrderStatus,
        policy => policy.RequireRole("Admin", "Manager", "Mechanic"));
    options.AddPolicy(AuthorizationPolicies.InventoryRead,
        policy => policy.RequireRole("Admin", "Manager", "Receptionist", "Mechanic"));
    options.AddPolicy(AuthorizationPolicies.InventoryManage,
        policy => policy.RequireRole("Admin", "Manager"));
    options.AddPolicy(AuthorizationPolicies.InventoryUsage,
        policy => policy.RequireRole("Admin", "Manager", "Mechanic"));
    options.AddPolicy(AuthorizationPolicies.InvoiceAccess,
        policy => policy.RequireRole("Admin", "Manager", "Receptionist"));
});
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();
builder.Services.AddCors(options => options.AddDefaultPolicy(policy => policy
    .WithOrigins("http://localhost:5173")
    .AllowAnyHeader()
    .AllowAnyMethod()
    .AllowCredentials()));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseExceptionHandler();
app.UseCors();
app.UseAuthentication();
app.UseAuthorization();
app.UseHangfireDashboard("/hangfire", new DashboardOptions
{
    Authorization = [new HangfireDashboardAuthorizationFilter()],
    DashboardTitle = "GarageHub háttérfolyamatok",
});
app.MapHealthChecks("/health");
app.MapAuthEndpoints();
app.MapCustomerEndpoints();
app.MapVehicleEndpoints();
app.MapUserEndpoints();
app.MapAppointmentEndpoints();
app.MapWorkOrderEndpoints();
app.MapInventoryEndpoints();
app.MapInvoiceEndpoints();
app.MapChatEndpoints();
app.MapDashboardEndpoints();
app.MapBackgroundJobEndpoints();
app.MapHub<StaffHub>("/hubs/staff").RequireAuthorization();

if (app.Environment.IsDevelopment())
{
    await app.Services.MigrateDatabaseAsync();
}

var recurringJobs = app.Services.GetRequiredService<IRecurringJobManager>();
var recurringOptions = new RecurringJobOptions { TimeZone = ResolveBusinessTimeZone() };
recurringJobs.AddOrUpdate<DailyReportJob>(
    "garagehub-daily-report",
    job => job.ExecuteAsync(),
    "0 18 * * *",
    recurringOptions);
recurringJobs.AddOrUpdate<ServiceReminderJob>(
    "garagehub-service-reminders",
    job => job.ExecuteAsync(),
    "0 8 * * *",
    recurringOptions);

static TimeZoneInfo ResolveBusinessTimeZone()
{
    try { return TimeZoneInfo.FindSystemTimeZoneById("Europe/Budapest"); }
    catch (TimeZoneNotFoundException) { return TimeZoneInfo.FindSystemTimeZoneById("Central Europe Standard Time"); }
}

app.Run();

public partial class Program;
