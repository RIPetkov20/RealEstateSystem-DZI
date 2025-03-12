using System.Collections.Generic;
using System.Threading.Tasks;
using Essentials.Results;

namespace RealEstateSystem.Services.Property.Contract;

public interface IPropertyService
{
    Task<IEnumerable<Models.Property>> GetAllPropertiesAsync();
    Task<Models.Property?> GetPropertyByIdAsync(int id);
    Task AddPropertyAsync(Models.Property propertyDto);
    Task UpdatePropertyAsync(Models.Property propertyDto);
    Task<StandardResult> DeletePropertyAsync(int id);
    List<string> GetPropertyAreas();
}