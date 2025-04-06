using System.Threading.Tasks;

namespace RealEstateSystem.Services.PdfExport.Contract;

public interface IPdfExportService
{
    Task<byte[]> GenerateContractPdfAsync(int contractId);
}