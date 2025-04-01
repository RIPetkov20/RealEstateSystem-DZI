using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using RealEstateSystem.Services.Contract.Contract;
using RealEstateSystem.Services.Contract.Internal;
using RealEstateSystem.Services.Property.Contract;
using RealEstateSystem.Services.Property.Internal;

namespace RealEstateSystem.Services.Contract;

public static class DependencyInjection
{
    public static IServiceCollection AddContractServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddScoped<IContractService, ContractService>();

        return services;
    }
}