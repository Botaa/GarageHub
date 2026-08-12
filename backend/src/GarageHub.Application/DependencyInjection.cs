using FluentValidation;
using GarageHub.Application.Auth;
using GarageHub.Application.Customers;
using GarageHub.Application.Vehicles;
using GarageHub.Application.Users;
using GarageHub.Application.Appointments;
using GarageHub.Application.WorkOrders;
using GarageHub.Application.Inventory;
using GarageHub.Application.Invoices;
using GarageHub.Application.Chat;
using GarageHub.Application.Dashboard;
using Microsoft.Extensions.DependencyInjection;

namespace GarageHub.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddValidatorsFromAssembly(typeof(DependencyInjection).Assembly);
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<ICustomerService, CustomerService>();
        services.AddScoped<IVehicleService, VehicleService>();
        services.AddScoped<IUserService, UserService>();
        services.AddScoped<IAppointmentService, AppointmentService>();
        services.AddScoped<IWorkOrderService, WorkOrderService>();
        services.AddScoped<IInventoryService, InventoryService>();
        services.AddScoped<IInvoiceService, InvoiceService>();
        services.AddScoped<IChatService, ChatService>();
        services.AddScoped<IDashboardService, DashboardService>();
        return services;
    }
}
