using System.Collections.Generic;
using System.Threading.Tasks;

namespace RealEstateSystem.Services.Property.Contract;

public interface IPropertyService
{
    Task<IEnumerable<PropertyViewModel>> GetAllPropertiesAsync();
    Task<PropertyViewModel> GetPropertyByIdAsync(int id);
    Task AddPropertyAsync(PropertyViewModel property);
    Task UpdatePropertyAsync(PropertyViewModel property);
    Task DeletePropertyAsync(int id);
}