using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace RealEstateSystem.Data;

public class ApplicationUser : IdentityUser<Guid>
{
    public ICollection<Contract> Contracts { get; set; } = new List<Contract>();
}