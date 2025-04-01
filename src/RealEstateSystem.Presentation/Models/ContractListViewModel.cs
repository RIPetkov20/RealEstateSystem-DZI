using System;
using System.Collections.Generic;
using RealEstateSystem.Data;

namespace RealEstateSystem.Presentation.Models;

public class ContractListViewModel
{
    public int PropertyId { get; set; }
    public DateTime ContractDate { get; set; }
    public DateTime ExpiryDate { get; set; }
    public int ContractTypeId { get; set; }
    public string? CounterpartyName { get; set; }
    public string? CounterpartyContact { get; set; }

    public IEnumerable<ContractViewModel> Contracts { get; set; } = new List<ContractViewModel>();
    public IEnumerable<ContractType> ContractTypes { get; set; } = new List<ContractType>();
}