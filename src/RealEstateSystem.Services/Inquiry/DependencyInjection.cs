using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using RealEstateSystem.Services.Inquiry.Contract;
using RealEstateSystem.Services.Inquiry.Internal;
using RealEstateSystem.Services.Property.Contract;
using RealEstateSystem.Services.Property.Internal;

namespace RealEstateSystem.Services.Inquiry;

public static class DependencyInjection
{
    public static IServiceCollection AddInquiryServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddScoped<IInquiryService, InquiryService>();

        return services;
    }
}