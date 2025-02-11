using System;

namespace RealEstateSystem.Presentation.Models;

public class MaintenanceRequestViewModel
{
    public int Id { get; set; }
    public int PropertyId { get; set; }
    public string? RequestType { get; set; }
    public string? Description { get; set; }
    public DateTime RequestDate { get; set; }
    public string? Status { get; set; }
}
