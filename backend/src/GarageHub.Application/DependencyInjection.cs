using FluentValidation;
using GarageHub.Application.Customers;
using GarageHub.Application.Vehicles;
using Microsoft.Extensions.DependencyInjection;

namespace GarageHub.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddValidatorsFromAssembly(typeof(DependencyInjection).Assembly);
        services.AddScoped<ICustomerService, CustomerService>();
        services.AddScoped<IVehicleService, VehicleService>();
        return services;
    }
}
