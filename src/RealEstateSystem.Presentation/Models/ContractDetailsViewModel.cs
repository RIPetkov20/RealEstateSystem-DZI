using System;

namespace RealEstateSystem.Presentation.Models;

public class ContractDetailsViewModel
{
    public int Id { get; set; }
    public int PropertyId { get; set; }
    public DateTime ContractDate { get; set; }
    public DateTime? ExpiryDate { get; set; }
    public int ContractTypeId { get; set; }
    public string? ContractTypeName { get; set; }
    public string? CounterpartyName { get; set; }
    public string? CounterpartyContact { get; set; }
}