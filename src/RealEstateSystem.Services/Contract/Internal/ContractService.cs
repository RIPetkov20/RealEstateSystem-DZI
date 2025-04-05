using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Essentials.Results;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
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

    public async Task<IEnumerable<ContractListingModel>> GetAllAsync()
    {
        var userId = this.GetCurrentUserId();

        var contracts = await this.context.Contracts
            .Where(c => c.UserId == userId)
            .OrderByDescending(c => c.ContractDate)
            .Select(c => new ContractListingModel
            {
                Id = c.Id,
                PropertyId = c.PropertyId,
                PropertyName = c.Property!.Name,
                ContractDate = c.ContractDate,
                ExpiryDate = c.ExpiryDate,
                ContractTypeName = c.ContractType!.Name,
                ClientName = c.Client!.Name,
                FinalPriceOrRent = c.FinalPriceOrRent,
            })
            .ToListAsync();

        return contracts;
    }

    public async Task<ContractDetailsModel> GetByIdAsync(int id)
    {
        var userId = this.GetCurrentUserId();

        var contract = await this.context.Contracts
            .Where(c => c.Id == id && c.UserId == userId)
            .Select(c => new ContractDetailsModel
            {
                Id = c.Id,
                PropertyId = c.PropertyId,
                PropertyName = c.Property!.Name,
                ContractDate = c.ContractDate,
                StartDate = c.StartDate,
                ExpiryDate = c.ExpiryDate,
                ContractTypeId = c.ContractTypeId,
                ContractTypeName = c.ContractType!.Name,
                MonthlyRent = c.MonthlyRent,
                SecurityDeposit = c.SecurityDeposit,
                FinalPriceOrRent = c.FinalPriceOrRent,
                PaymentMethodId = c.PaymentMethodId,
                PaymentMethodName = c.PaymentMethod != null ? c.PaymentMethod.Name : null,
                PaymentTerms = c.PaymentTerms,
                AdditionalConditions = c.AdditionalConditions,
                Client = new ClientModel
                {
                    Id = c.Client!.Id,
                    Name = c.Client.Name,
                    IdentificationNumber = c.Client.IdentificationNumber,
                    IdCardNumber = c.Client.IdCardNumber,
                    IssuedOn = c.Client.IssuedOn,
                    IssuedBy = c.Client.IssuedBy,
                    Address = c.Client.Address,
                    PhoneNumber = c.Client.PhoneNumber,
                    IsLegalEntity = c.Client.IsLegalEntity,
                    UIC = c.Client.UIC,
                    RepresentativeOfficeName = c.Client.RepresentativeOfficeName,
                },
                LandlordOrSeller = new LandlordOrSellerModel
                {
                    Id = c.LandlordOrSeller!.Id,
                    Name = c.LandlordOrSeller.Name,
                    IdentificationNumber = c.LandlordOrSeller.IdentificationNumber,
                    IdCardNumber = c.LandlordOrSeller.IdCardNumber,
                    IssuedOn = c.LandlordOrSeller.IssuedOn,
                    IssuedBy = c.LandlordOrSeller.IssuedBy,
                    Address = c.LandlordOrSeller.Address,
                    PhoneNumber = c.LandlordOrSeller.PhoneNumber,
                    IsLegalEntity = c.LandlordOrSeller.IsLegalEntity,
                    UIC = c.LandlordOrSeller.UIC,
                    RepresentativeOfficeName = c.LandlordOrSeller.RepresentativeOfficeName,
                },
            })
            .FirstOrDefaultAsync();

        return contract!;
    }

    public async Task<int> CreateAsync(ContractFormModel model)
    {
        var userId = this.GetCurrentUserId();

        // Create or find client
        var client = await this.GetOrCreateClientAsync(model.Client!);

        // Create or find landlord/seller
        var landlordOrSeller = await this.GetOrCreateLandlordOrSellerAsync(model.LandlordOrSeller!);

        var contract = new Data.Contract
        {
            PropertyId = model.PropertyId,
            ContractDate = model.ContractDate,
            StartDate = model.StartDate,
            ExpiryDate = model.ExpiryDate,
            ContractTypeId = model.ContractTypeId,
            PaymentMethodId = model.PaymentMethodId,
            ClientId = client.Id,
            LandlordOrSellerId = landlordOrSeller.Id,
            FinalPriceOrRent = model.FinalPriceOrRent,
            UserId = userId,
        };

        var contractType = await this.context.ContractTypes.FindAsync(model.ContractTypeId);
        if (contractType!.Name != null && contractType.Name.Contains("За наемане"))
        {
            // Set rental-specific fields only for Rent contracts
            contract.MonthlyRent = model.MonthlyRent;
            contract.SecurityDeposit = model.SecurityDeposit;
        }

        contract.PaymentTerms = model.PaymentTerms;
        contract.AdditionalConditions = model.AdditionalConditions;

        await this.context.Contracts.AddAsync(contract);

        // Update property status based on contract type
        var property = await this.context.Properties
            .Where(p => p.Id == model.PropertyId && p.UserId == userId)
            .FirstOrDefaultAsync();

        if (property != null)
        {
            // Assuming contract types "Rent" has Id=1 and "Sale" has Id=2
            if (contractType.Name != null && contractType.Name.Contains("За наемане"))
            {
                // Set property status to "Rented" (assuming Id=2)
                property.PropertyStatusId = 2; // Rented status
            }
            else if (contractType.Name != null && contractType.Name.Contains("За продажба"))
            {
                // Set property status to "Sold" (assuming Id=3)
                property.PropertyStatusId = 3; // Sold status
            }
        }

        await this.context.SaveChangesAsync();
        return contract.Id;
    }

    public async Task UpdateAsync(int id, ContractFormModel model)
    {
        var userId = this.GetCurrentUserId();

        var contract = await this.context.Contracts
            .Where(c => c.Id == id && c.UserId == userId)
            .FirstOrDefaultAsync();

        if (contract == null)
        {
            throw new InvalidOperationException($"Contract with ID {id} not found or doesn't belong to current user.");
        }

        // Update or create client
        var client = await this.GetOrCreateClientAsync(model.Client!);

        // Update or create landlord/seller
        var landlordOrSeller = await this.GetOrCreateLandlordOrSellerAsync(model.LandlordOrSeller!);

        contract.PropertyId = model.PropertyId;
        contract.ContractDate = model.ContractDate;
        contract.StartDate = model.StartDate;
        contract.ExpiryDate = model.ExpiryDate;
        contract.ContractTypeId = model.ContractTypeId;
        contract.ClientId = client.Id;
        contract.LandlordOrSellerId = landlordOrSeller.Id;
        contract.FinalPriceOrRent = model.FinalPriceOrRent;
        contract.PaymentMethodId = model.PaymentMethodId;
        contract.PaymentTerms = model.PaymentTerms;
        contract.AdditionalConditions = model.AdditionalConditions;
        contract.UpdatedAt = DateTime.UtcNow;

        // Check the contract type and set appropriate fields
        var contractType = await this.context.ContractTypes.FindAsync(model.ContractTypeId);
        if (contractType!.Name != null && contractType.Name.Contains("За наемане"))
        {
            // Set rental-specific fields only for Rent contracts
            contract.MonthlyRent = model.MonthlyRent;
            contract.SecurityDeposit = model.SecurityDeposit;
        }
        else
        {
            // For non-rental contracts, clear the rental-specific fields
            contract.MonthlyRent = null;
            contract.SecurityDeposit = null;
        }

        // Check if contract type has changed and update property status accordingly
        var oldContractType = await this.context.ContractTypes.FindAsync(contract.ContractTypeId);
        var newContractType = await this.context.ContractTypes.FindAsync(model.ContractTypeId);

        if (oldContractType!.Name != newContractType!.Name)
        {
            var property = await this.context.Properties
                .Where(p => p.Id == model.PropertyId && p.UserId == userId)
                .FirstOrDefaultAsync();

            if (property != null)
            {
                // Assuming contract types "Rent" has Id=1 and "Sale" has Id=2
                if (newContractType.Name != null && newContractType.Name.Contains("За наемане"))
                {
                    // Set property status to "Rented" (assuming Id=2)
                    property.PropertyStatusId = 2; // Rented status
                }
                else if (newContractType.Name != null && newContractType.Name.Contains("За продажба"))
                {
                    // Set property status to "Sold" (assuming Id=3)
                    property.PropertyStatusId = 3; // Sold status
                }
            }
        }

        await this.context.SaveChangesAsync();
    }

    /*public async Task DeleteAsync(int id)
    {
        var userId = this.GetCurrentUserId();

        var contract = await this.context.Contracts
            .Where(c => c.Id == id && c.UserId == userId)
            .FirstOrDefaultAsync();

        if (contract == null)
        {
            throw new InvalidOperationException($"Contract with ID {id} not found or doesn't belong to current user.");
        }

        // Update property status back to Available (assuming Id=1)
        var property = await this.context.Properties
            .Where(p => p.Id == contract.PropertyId && p.UserId == userId)
            .FirstOrDefaultAsync();

        if (property != null)
        {
            property.PropertyStatusId = 1; // Available status
        }

        this.context.Contracts.Remove(contract);
        await this.context.SaveChangesAsync();
    }*/

    public async Task<IEnumerable<PaymentMethodModel>> GetPaymentMethodsAsync()
    {
        return await this.context.PaymentMethods
            .Select(pm => new PaymentMethodModel
            {
                Id = pm.Id,
                Name = pm.Name,
            }).ToListAsync();
    }

    public async Task<StandardResult> DeleteAsync(int id)
    {
        var userId = this.GetCurrentUserId();

        var contract = await this.context.Contracts
            .Where(c => c.Id == id && c.UserId == userId)
            .FirstOrDefaultAsync();

        if (contract != null)
        {
            // Update property status back to Available (assuming Id=1)
            var property = await this.context.Properties
                .Where(p => p.Id == contract.PropertyId && p.UserId == userId)
                .FirstOrDefaultAsync();

            if (property != null)
            {
                property.PropertyStatusId = 1; // Available status
            }

            this.context.Contracts.Remove(contract);
            await this.context.SaveChangesAsync();
            return StandardResult.SuccessfulResult();
        }

        return StandardResult.UnsuccessfulResult("Error during deleting contract");
    }

    public async Task<bool> ExistsAsync(int id)
    {
        var userId = this.GetCurrentUserId();
        return await this.context.Contracts
            .AnyAsync(c => c.Id == id && c.UserId == userId);
    }

    public async Task<IEnumerable<ContractTypeModel>> GetContractTypesAsync()
    {
        return await this.context.ContractTypes
            .Select(ct => new ContractTypeModel
            {
                Id = ct.Id,
                Name = ct.Name,
            }).ToListAsync();
    }

    public async Task<IEnumerable<EntityTypeModel>> GetEntityTypesAsync()
    {
        // Create a list of entity types
        return new List<EntityTypeModel>
        {
            new EntityTypeModel { Id = 0, Name = "Физическо лице" },
            new EntityTypeModel { Id = 1, Name = "Юридическо лице" },
        };
    }

    private async Task<Client> GetOrCreateClientAsync(ClientModel model)
    {
        if (model == null)
        {
            throw new ArgumentNullException(nameof(model), "Client model cannot be null");
        }

        Client? client = null;

        if (model.Id > 0)
        {
            client = await this.context.Clients.FindAsync(model.Id);

            if (client != null)
            {
                // Update existing client
                client.IsLegalEntity = model.IsLegalEntity;

                // Common fields
                client.Name = model.Name ?? string.Empty;
                client.Address = model.Address ?? string.Empty;
                client.PhoneNumber = model.PhoneNumber;

                if (model.IsLegalEntity)
                {
                    // Update legal entity fields
                    client.UIC = model.UIC ?? string.Empty;
                    client.RepresentativeOfficeName = model.RepresentativeOfficeName ?? string.Empty;

                    // Clear natural person fields
                    client.IdentificationNumber = null;
                    client.IdCardNumber = null;
                    client.IssuedOn = null;
                    client.IssuedBy = null;
                }
                else
                {
                    // Update natural person fields
                    client.IdentificationNumber = model.IdentificationNumber;
                    client.IdCardNumber = model.IdCardNumber ?? string.Empty;
                    client.IssuedOn = model.IssuedOn;
                    client.IssuedBy = model.IssuedBy ?? string.Empty;

                    // Clear legal entity fields
                    client.UIC = null;
                    client.RepresentativeOfficeName = null;
                }

                return client;
            }
        }

        // Create new client
        client = new Client
        {
            IsLegalEntity = model.IsLegalEntity,
            Name = model.Name ?? string.Empty,
            Address = model.Address ?? string.Empty,
            PhoneNumber = model.PhoneNumber,
        };

        if (model.IsLegalEntity)
        {
            // Set legal entity fields
            client.UIC = model.UIC ?? string.Empty;
            client.RepresentativeOfficeName = model.RepresentativeOfficeName ?? string.Empty;
        }
        else
        {
            // Set natural person fields
            client.IdentificationNumber = model.IdentificationNumber;
            client.IdCardNumber = model.IdCardNumber ?? string.Empty;
            client.IssuedOn = model.IssuedOn;
            client.IssuedBy = model.IssuedBy ?? string.Empty;
        }

        await this.context.Clients.AddAsync(client);
        await this.context.SaveChangesAsync();
        return client;
    }

    private async Task<LandlordOrSeller> GetOrCreateLandlordOrSellerAsync(LandlordOrSellerModel model)
    {
        if (model == null)
        {
            throw new ArgumentNullException(nameof(model), "LandlordOrSeller model cannot be null");
        }

        LandlordOrSeller? landlordOrSeller = null;

        if (model.Id > 0)
        {
            landlordOrSeller = await this.context.LandlordOrSellers.FindAsync(model.Id);

            if (landlordOrSeller != null)
            {
                // Update existing landlord/seller
                landlordOrSeller.IsLegalEntity = model.IsLegalEntity;

                // Common fields
                landlordOrSeller.Name = model.Name ?? string.Empty;
                landlordOrSeller.Address = model.Address ?? string.Empty;
                landlordOrSeller.PhoneNumber = model.PhoneNumber;

                if (model.IsLegalEntity)
                {
                    // Update legal entity fields
                    landlordOrSeller.UIC = model.UIC ?? string.Empty;
                    landlordOrSeller.RepresentativeOfficeName = model.RepresentativeOfficeName ?? string.Empty;

                    // Clear natural person fields
                    landlordOrSeller.IdentificationNumber = null;
                    landlordOrSeller.IdCardNumber = null;
                    landlordOrSeller.IssuedOn = null;
                    landlordOrSeller.IssuedBy = null;
                }
                else
                {
                    landlordOrSeller!.IdentificationNumber = model.IdentificationNumber;
                    landlordOrSeller.IdCardNumber = model.IdCardNumber ?? string.Empty;
                    landlordOrSeller.IssuedOn = model.IssuedOn;
                    landlordOrSeller.IssuedBy = model.IssuedBy ?? string.Empty;

                    // Clear legal entity fields
                    landlordOrSeller.UIC = null;
                    landlordOrSeller.RepresentativeOfficeName = null;
                }

                return landlordOrSeller;
            }
        }

        // Create new landlord/seller
        landlordOrSeller = new LandlordOrSeller
        {
            IsLegalEntity = model.IsLegalEntity,
            Name = model.Name ?? string.Empty,
            Address = model.Address ?? string.Empty,
            PhoneNumber = model.PhoneNumber,
        };

        if (model.IsLegalEntity)
        {
            // Set legal entity fields
            landlordOrSeller.UIC = model.UIC ?? string.Empty;
            landlordOrSeller.RepresentativeOfficeName = model.RepresentativeOfficeName ?? string.Empty;
        }
        else
        {
            // Set natural person fields
            landlordOrSeller.IdentificationNumber = model.IdentificationNumber;
            landlordOrSeller.IdCardNumber = model.IdCardNumber ?? string.Empty;
            landlordOrSeller.IssuedOn = model.IssuedOn;
            landlordOrSeller.IssuedBy = model.IssuedBy ?? string.Empty;
        }

        await this.context.LandlordOrSellers.AddAsync(landlordOrSeller);
        await this.context.SaveChangesAsync();
        return landlordOrSeller;
    }

    private Guid GetCurrentUserId()
    {
        var userId = this.httpContextAccessor.HttpContext?.User?.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userId))
        {
            throw new InvalidOperationException("User is not authenticated.");
        }

        return Guid.Parse(userId);
    }
}