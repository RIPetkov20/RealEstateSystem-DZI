using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using RealEstateSystem.Data;
using RealEstateSystem.Services.Contract.Contract;
using RealEstateSystem.Services.Contract.Models;

namespace RealEstateSystem.Services.Contract.Internal;

internal class ContractService : IContractService
{
    private readonly RealEstateDbContext context;
    private readonly IHttpContextAccessor httpContextAccessor;

    public ContractService(RealEstateDbContext context, IHttpContextAccessor httpContextAccessor)
    {
        this.context = context;
        this.httpContextAccessor = httpContextAccessor;
    }

    public async Task<List<ContractModel>> GetAllContractsAsync()
    {
        var userId = this.GetCurrentUserId();
        return await this.context.Contracts
            .Select(c => new ContractModel
            {
                Id = c.Id,
                PropertyId = c.PropertyId,
                ContractDate = c.ContractDate,
                ExpiryDate = c.ExpiryDate,
                ContractTypeId = c.ContractTypeId,
                ContractTypeName = c.ContractType != null ? c.ContractType.Name : null,
                CounterpartyName = c.CounterpartyName,
                CounterpartyContact = c.CounterpartyContact,
            })
            .ToListAsync();
    }

    // Retrieve contracts for a specific property as DTOs
    public async Task<List<ContractModel>> GetContractsByPropertyIdAsync(int propertyId)
    {
        var contracts = await this.context.Contracts
            .Include(c => c.ContractType)
            .Include(c => c.Property)
            .Where(c => c.PropertyId == propertyId)
            .ToListAsync();

        var contractModels = contracts.Select(c => new ContractModel
        {
            Id = c.Id,
            PropertyId = c.PropertyId,
            ContractDate = c.ContractDate,
            ExpiryDate = c.ExpiryDate,
            ContractTypeId = c.ContractTypeId,
            ContractTypeName = c.ContractType?.Name,
            CounterpartyName = c.CounterpartyName,
            CounterpartyContact = c.CounterpartyContact,
        }).ToList();

        return contractModels;
    }

    // Retrieve a single contract by its Id as DTO
    public async Task<ContractModel?> GetContractByIdAsync(int contractId)
    {
        var contract = await this.context.Contracts
            .Include(c => c.ContractType)
            .Include(c => c.Property)
            .FirstOrDefaultAsync(c => c.Id == contractId);

        if (contract == null)
        {
            return null;
        }

        var model = new ContractModel
        {
            Id = contract.Id,
            PropertyId = contract.PropertyId,
            ContractDate = contract.ContractDate,
            ExpiryDate = contract.ExpiryDate,
            ContractTypeId = contract.ContractTypeId,
            ContractTypeName = contract.ContractType?.Name,
            CounterpartyName = contract.CounterpartyName,
            CounterpartyContact = contract.CounterpartyContact,
        };

        return model;
    }

    // Create a new contract from DTO and update the property status accordingly.
    public async Task CreateContractAsync(ContractModel model)
    {
        // Map the incoming DTO to the data entity inline.
        var contract = new Data.Contract
        {
            PropertyId = model.PropertyId,
            ContractDate = model.ContractDate,
            ExpiryDate = model.ExpiryDate,
            ContractTypeId = model.ContractTypeId,
            CounterpartyName = model.CounterpartyName,
            CounterpartyContact = model.CounterpartyContact,
        };

        this.context.Contracts.Add(contract);

        // Update property status based on contract type.
        var property = await this.context.Properties.FindAsync(contract.PropertyId);
        if (property != null)
        {
            var contractType = await this.context.ContractTypes.FindAsync(contract.ContractTypeId);
            if (contractType != null)
            {
                if (contractType.Name?.ToLower() == "sale")
                {
                    property.IsForSale = false;
                }
                else if (contractType.Name?.ToLower() == "rent")
                {
                    property.IsForRent = false;
                }
            }
        }

        await this.context.SaveChangesAsync();

        // Update the DTO with the generated Id.
        model.Id = contract.Id;
    }

    // Update an existing contract using the DTO.
    public async Task UpdateContractAsync(ContractModel model)
    {
        // Load the existing contract entity from the DB.
        var contract = await this.context.Contracts.FindAsync(model.Id);
        if (contract == null)
        {
            return; // Or throw an exception if needed.
        }

        // Update fields inline.
        contract.ContractDate = model.ContractDate;
        contract.ExpiryDate = model.ExpiryDate;
        contract.ContractTypeId = model.ContractTypeId;
        contract.CounterpartyName = model.CounterpartyName;
        contract.CounterpartyContact = model.CounterpartyContact;

        this.context.Contracts.Update(contract);
        await this.context.SaveChangesAsync();
    }

    // Delete a contract by its Id.
    public async Task DeleteContractAsync(int contractId)
    {
        var contract = await this.context.Contracts.FindAsync(contractId);
        if (contract != null)
        {
            this.context.Contracts.Remove(contract);
            await this.context.SaveChangesAsync();
        }
    }

    private Guid GetCurrentUserId()
    {
        var userIdClaim = this.httpContextAccessor.HttpContext?.User.FindFirst(ClaimTypes.NameIdentifier);
        if (userIdClaim == null)
        {
            throw new UnauthorizedAccessException("User is not authenticated");
        }

        return Guid.Parse(userIdClaim.Value);
    }
}