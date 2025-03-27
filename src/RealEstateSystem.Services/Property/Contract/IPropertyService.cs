using System.Collections.Generic;
using System.Threading.Tasks;
using Essentials.Results;
using RealEstateSystem.Common;
using RealEstateSystem.Data;
using RealEstateSystem.Services.Property.Models;

namespace RealEstateSystem.Services.Property.Contract;

public interface IPropertyService
{
    Task<IEnumerable<Models.Property>> GetAllPropertiesAsync();
    Task<Models.Property?> GetPropertyByIdAsync(int id);
    Task AddPropertyAsync(Models.Property propertyDto);
    Task UpdatePropertyAsync(Models.Property propertyDto);
    Task<StandardResult> DeletePropertyAsync(int id);
    Task<List<Area>> GetPropertyAreasAsync();
    Task<List<PropertyType>> GetPropertyTypesAsync();
    Task<List<ConstructionType>> GetConstructionTypesAsync();
    Task<List<DegreeOfCompletion>> GetDegreesOfCompletionAsync();
    Task<List<Floor>> GetFloorsAsync();
    Task<IEnumerable<Models.PropertyImage>> GetPropertyImagesAsync(int propertyId);
}