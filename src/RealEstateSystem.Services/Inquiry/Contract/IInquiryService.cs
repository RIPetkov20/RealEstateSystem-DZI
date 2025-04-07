using System.Collections.Generic;
using System.Threading.Tasks;
using Essentials.Results;
using RealEstateSystem.Services.Inquiry.Models;

namespace RealEstateSystem.Services.Inquiry.Contract;

public interface IInquiryService
{
    Task<IEnumerable<InquiryListingModel>> GetAllForPropertyManagerAsync();
    Task<IEnumerable<InquiryListingModel>> GetAllForClientAsync();
    Task<InquiryDetailsModel> GetByIdAsync(int id);
    Task<int> CreateAsync(InquiryFormModel model);
    Task UpdateStatusAsync(int id, int statusId);
    Task<StandardResult> DeleteAsync(int id);
    Task<bool> ExistsAsync(int id);
    Task<int> GetUnreadInquiriesCountAsync();
    Task MarkAsReadAsync(int id);
    Task<IEnumerable<InquiryTypeModel>> GetInquiryTypesAsync();
    Task<IEnumerable<InquiryStatusModel>> GetInquiryStatusesAsync();
}