using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using RealEstateSystem.Services.Inquiry.Contract;

namespace RealEstateSystem.Presentation.ViewComponent;

public class UnreadInquiriesCountViewComponent : Microsoft.AspNetCore.Mvc.ViewComponent
{
    private readonly IInquiryService inquiryService;

    public UnreadInquiriesCountViewComponent(IInquiryService inquiryService)
    {
        this.inquiryService = inquiryService;
    }

    public async Task<IViewComponentResult> InvokeAsync()
    {
        var unreadCount = await this.inquiryService.GetUnreadInquiriesCountAsync();

        if (unreadCount > 0)
        {
            return this.View("Default", unreadCount);
        }

        return this.Content(string.Empty);
    }
}