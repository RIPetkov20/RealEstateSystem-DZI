using System;
using System.Collections.Generic;
using RealEstateSystem.Data;

namespace RealEstateSystem.Presentation.Models;
public class PropertyListViewModel
{
    public IEnumerable<PropertyViewModel> Properties { get; set; } = new List<PropertyViewModel>();
    public IEnumerable<Area> AvailableAreas { get; set; } = new List<Area>();
    public IEnumerable<PropertyType> AvailablePropertyTypes { get; set; } = new List<PropertyType>();
    public int? SelectedAreaId { get; set; }
    public int? SelectedPropertyTypeId { get; set; }
    public PagingInfo PagingInfo { get; set; } = new PagingInfo();
    public bool HasActiveContract { get; set; }
}