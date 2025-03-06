using System;
using System.Collections.Generic;

namespace RealEstateSystem.Presentation.Models;
public class PropertyListViewModel
{
    public IEnumerable<PropertyViewModel> Properties { get; set; } = new List<PropertyViewModel>();
    public PagingInfo PagingInfo { get; set; } = new PagingInfo();
}