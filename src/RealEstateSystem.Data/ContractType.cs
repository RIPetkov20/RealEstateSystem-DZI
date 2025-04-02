using System.Collections.Generic;

namespace RealEstateSystem.Data;

public class ContractType
{
    public int Id { get; set; }
    public string? Name { get; set; }

    public ICollection<Contract> Contracts { get; set; } = new List<Contract>();
}