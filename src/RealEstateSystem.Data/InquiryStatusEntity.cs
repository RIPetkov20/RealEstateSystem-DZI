using System.Collections.Generic;

namespace RealEstateSystem.Data;

public class InquiryStatusEntity
{
    public int Id { get; set; }
    public string? Name { get; set; }
    public ICollection<PropertyInquiry>? PropertyInquiries { get; set; }
}