using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using QuestPDF.Infrastructure;
using RealEstateSystem.Services.Common;
using RealEstateSystem.Services.Contract;
using RealEstateSystem.Services.Identity;
using RealEstateSystem.Services.Inquiry;
using RealEstateSystem.Services.PdfExport;
using RealEstateSystem.Services.Property;

namespace RealEstateSystem.Services;

public static class DependencyInjection
{
    public static IServiceCollection AddServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        QuestPDF.Settings.License = LicenseType.Community;
        services.AddCommonServices(configuration);
        services.AddIdentityServices();
        services.AddPropertyServices(configuration);
        services.AddContractServices(configuration);
        services.AddPdfExportServices(configuration);
        services.AddInquiryServices(configuration);

        return services;
    }
}