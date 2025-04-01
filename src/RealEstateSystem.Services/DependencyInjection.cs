using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using RealEstateSystem.Services.Common;
using RealEstateSystem.Services.Contract;
using RealEstateSystem.Services.Identity;
using RealEstateSystem.Services.Property;

namespace RealEstateSystem.Services;

public static class DependencyInjection
{
    public static IServiceCollection AddServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddCommonServices(configuration);
        services.AddIdentityServices();
        services.AddPropertyServices(configuration);
        services.AddContractServices(configuration);

        return services;
    }
}