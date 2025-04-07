using System.Collections.Generic;

namespace RealEstateSystem.Presentation.Models;

public class InquiryListViewModel
{
    public List<InquiryListItemViewModel> Inquiries { get; set; } = new List<InquiryListItemViewModel>();
    public PagingInfo PagingInfo { get; set; } = new PagingInfo();
}