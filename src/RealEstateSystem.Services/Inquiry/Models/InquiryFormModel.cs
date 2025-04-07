namespace RealEstateSystem.Services.Inquiry.Models;

public class InquiryFormModel
{
    public int PropertyId { get; set; }
    public string Message { get; set; } = string.Empty;
    public int InquiryTypeId { get; set; }
}