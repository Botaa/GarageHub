using GarageHub.Application.Customers;
using GarageHub.Application.Vehicles;
using GarageHub.Application.Auth;
using GarageHub.Infrastructure.Auth;
using GarageHub.Application.Common.Caching;
using GarageHub.Infrastructure.Caching;
using GarageHub.Application.Appointments;
using GarageHub.Application.WorkOrders;
using GarageHub.Application.Inventory;
using GarageHub.Application.Invoices;
using GarageHub.Application.Chat;
using GarageHub.Application.Dashboard;
using GarageHub.Infrastructure.Health;
using GarageHub.Infrastructure.Persistence;
using GarageHub.Infrastructure.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace GarageHub.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("Database")
            ?? throw new InvalidOperationException("Connection string 'Database' is not configured.");

        services.AddDbContext<GarageHubDbContext>(options =>
            options.UseNpgsql(connectionString));
        services.AddStackExchangeRedisCache(options =>
        {
            options.Configuration = configuration.GetConnectionString("Redis")
                ?? throw new InvalidOperationException("Connection string 'Redis' is not configured.");
            options.InstanceName = "garagehub:";
        });
        services.AddSingleton<ICacheService, DistributedCacheService>();
        services.AddScoped<ICustomerRepository, CustomerRepository>();
        services.AddScoped<IVehicleRepository, VehicleRepository>();
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IRefreshTokenRepository, RefreshTokenRepository>();
        services.AddScoped<IPasswordService, PasswordService>();
        services.AddScoped<DatabaseSeeder>();
        services.AddScoped<IAppointmentRepository, AppointmentRepository>();
        services.AddScoped<IWorkOrderRepository, WorkOrderRepository>();
        services.AddScoped<IInventoryRepository, InventoryRepository>();
        services.AddScoped<IInvoiceRepository, InvoiceRepository>();
        services.AddScoped<IChatRepository, ChatRepository>();
        services.AddScoped<IDashboardRepository, DashboardRepository>();
        services.AddHealthChecks().AddCheck<DatabaseHealthCheck>("database");

        return services;
    }
}
