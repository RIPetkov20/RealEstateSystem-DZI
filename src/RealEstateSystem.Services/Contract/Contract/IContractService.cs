using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using RealEstateSystem.Data;
using RealEstateSystem.Services.Contract.Models;

namespace RealEstateSystem.Services.Contract.Contract;

public interface IContractService
{
    Task<List<ContractModel>> GetAllContractsAsync();
    Task CreateContractAsync(ContractModel model);
    Task UpdateContractAsync(ContractModel model);
    Task DeleteContractAsync(int contractId);
    Task<ContractModel?> GetContractByIdAsync(int contractId);
    /*Task<IEnumerable<ContractModel>> GetContractsByUserIdAsync(Guid userId);*/
    Task<List<ContractModel>> GetContractsByPropertyIdAsync(int propertyId);
}