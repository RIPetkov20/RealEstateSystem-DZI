using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using RealEstateSystem.Services.PdfExport.Contract;
using RealEstateSystem.Services.PdfExport.Internal;
using RealEstateSystem.Services.Property.Contract;
using RealEstateSystem.Services.Property.Internal;

namespace RealEstateSystem.Services.PdfExport;

public static class DependencyInjection
{
    public static IServiceCollection AddPdfExportServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddScoped<IPdfExportService, PdfExportService>();

        return services;
    }
}