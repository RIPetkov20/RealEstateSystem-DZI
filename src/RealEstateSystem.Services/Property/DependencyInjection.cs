/*using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using RealEstateSystem.Services.Property.Contract;
using RealEstateSystem.Services.Property.Internal;

namespace RealEstateSystem.Services.Property;

public static class DependencyInjection
{
    public static IServiceCollection AddPropertyServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddScoped<IPropertyService, PropertyService>();

        return services;
    }
}*/