using System.Collections.Generic;

namespace RealEstateSystem.Presentation.Models;

public class ContractListViewModel
{
    public IEnumerable<ContractIndexViewModel> Contracts { get; set; } = new List<ContractIndexViewModel>();
    public PagingInfo PagingInfo { get; set; } = new PagingInfo();
}