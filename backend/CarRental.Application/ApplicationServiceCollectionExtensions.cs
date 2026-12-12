using Microsoft.Extensions.DependencyInjection;
using CarRental.Application.Services;

namespace CarRental.Application;

public static class ApplicationServiceCollectionExtensions
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<ICarService, CarService>();
        return services;
    }
}