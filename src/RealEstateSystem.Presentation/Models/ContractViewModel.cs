using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.Rendering;
using RealEstateSystem.Data;

namespace RealEstateSystem.Presentation.Models;

public class ContractViewModel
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