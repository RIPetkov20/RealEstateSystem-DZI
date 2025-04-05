using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Essentials.Results;
using RealEstateSystem.Data;
using RealEstateSystem.Services.Contract.Models;

namespace RealEstateSystem.Services.Contract.Contract;

public interface IContractService
{
    Task<IEnumerable<ContractListingModel>> GetAllAsync();
    Task<ContractDetailsModel> GetByIdAsync(int id);
    Task<int> CreateAsync(ContractFormModel model);
    Task UpdateAsync(int id, ContractFormModel model);
    Task<StandardResult> DeleteAsync(int id);
    Task<bool> ExistsAsync(int id);
    Task<IEnumerable<ContractTypeModel>> GetContractTypesAsync();
    Task<IEnumerable<EntityTypeModel>> GetEntityTypesAsync();
    Task<IEnumerable<PaymentMethodModel>> GetPaymentMethodsAsync();
}