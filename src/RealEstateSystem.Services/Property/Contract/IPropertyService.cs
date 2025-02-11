using System.Collections.Generic;
using System.Threading.Tasks;
using RealEstateSystem.Services.DTOs;

namespace RealEstateSystem.Services.Property.Contract;

public interface IPropertyService
{
    IEnumerable<PropertyDTO> GetAllProperties();
    PropertyDTO GetPropertyById(int id);
    void AddProperty(PropertyDTO property);
    void UpdateProperty(PropertyDTO property);
    void DeleteProperty(int id);
}