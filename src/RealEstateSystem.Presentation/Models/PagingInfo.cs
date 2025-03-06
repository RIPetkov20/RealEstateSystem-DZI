using System;

namespace RealEstateSystem.Presentation.Models;

public class PagingInfo
{
    public int CurrentPage { get; set; }
    public int ItemsPerPage { get; set; }
    public int TotalItems { get; set; }
    public int TotalPages => (int)Math.Ceiling((decimal)this.TotalItems / this.ItemsPerPage);
}