using System;
using System.Linq;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using RealEstateSystem.Data;
using RealEstateSystem.Services.Contract.Contract;
using RealEstateSystem.Services.Contract.Models;
using RealEstateSystem.Services.Property.Contract;
using Xunit;

namespace RealEstateSystem.Presentation.Tests;

public class ContractIntegrationTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly CustomWebApplicationFactory webApplicationFactory;

    public ContractIntegrationTests(CustomWebApplicationFactory webApplicationFactory)
    {
        this.webApplicationFactory = webApplicationFactory;
    }

    [Fact]
    public async Task CreateRentalContractAsync_OnValidInput_ShouldCreateContractAndUpdatePropertyStatus()
    {
        // Arrange
        using var scope = this.webApplicationFactory.Services.CreateScope();
        var contractService = scope.ServiceProvider.GetRequiredService<IContractService>();
        var dbContext = scope.ServiceProvider.GetRequiredService<RealEstateDbContext>();

        // Get the first property for testing
        var property = await dbContext.Properties.FirstOrDefaultAsync();
        property.Should().NotBeNull("Test property should exist in the database");

        // Create contract model for rental
        var contractModel = CreateRentalContractModel(property.Id);

        // Act
        var contractId = await contractService.CreateAsync(contractModel);

        // Assert
        contractId.Should().BeGreaterThan(0);

        // Verify contract was created
        var contract = await dbContext.Contracts
            .Include(c => c.Client)
            .Include(c => c.LandlordOrSeller)
            .FirstOrDefaultAsync(c => c.Id == contractId);
        
        contract.Should().NotBeNull();
        contract!.PropertyId.Should().Be(property.Id);
        contract.ContractDate.Should().Be(contractModel.ContractDate);
        contract.StartDate.Should().Be(contractModel.StartDate);
        contract.ExpiryDate.Should().Be(contractModel.ExpiryDate);
        contract.ContractTypeId.Should().Be(contractModel.ContractTypeId);
        contract.FinalPriceOrRent.Should().Be(contractModel.FinalPriceOrRent);
        contract.MonthlyRent.Should().Be(contractModel.MonthlyRent);
        contract.SecurityDeposit.Should().Be(contractModel.SecurityDeposit);
        
        // Verify client was created
        contract.Client.Should().NotBeNull();
        contract.Client!.Name.Should().Be(contractModel.Client!.Name);
        contract.Client.Address.Should().Be(contractModel.Client.Address);
        contract.Client.PhoneNumber.Should().Be(contractModel.Client.PhoneNumber);
        contract.Client.IsLegalEntity.Should().Be(contractModel.Client.IsLegalEntity);
        
        // Verify landlord was created
        contract.LandlordOrSeller.Should().NotBeNull();
        contract.LandlordOrSeller!.Name.Should().Be(contractModel.LandlordOrSeller!.Name);
        contract.LandlordOrSeller.Address.Should().Be(contractModel.LandlordOrSeller.Address);
        contract.LandlordOrSeller.PhoneNumber.Should().Be(contractModel.LandlordOrSeller.PhoneNumber);
        contract.LandlordOrSeller.IsLegalEntity.Should().Be(contractModel.LandlordOrSeller.IsLegalEntity);
        
        // Verify property status was updated
        await dbContext.Entry(property).ReloadAsync();
        property.PropertyStatusId.Should().Be(2); // Нает
    }

    [Fact]
    public async Task CreateSaleContractAsync_OnValidInput_ShouldCreateContractAndUpdatePropertyStatus()
    {
        // Arrange
        using var scope = this.webApplicationFactory.Services.CreateScope();
        var contractService = scope.ServiceProvider.GetRequiredService<IContractService>();
        var dbContext = scope.ServiceProvider.GetRequiredService<RealEstateDbContext>();

        // Get the second property for testing
        var property = await dbContext.Properties.Skip(1).FirstOrDefaultAsync();
        property.Should().NotBeNull("Test property should exist in the database");

        // Create contract model for sale
        var contractModel = CreateSaleContractModel(property.Id);

        // Act
        var contractId = await contractService.CreateAsync(contractModel);

        // Assert
        contractId.Should().BeGreaterThan(0);

        // Verify contract was created
        var contract = await dbContext.Contracts
            .Include(c => c.Client)
            .Include(c => c.LandlordOrSeller)
            .FirstOrDefaultAsync(c => c.Id == contractId);
        
        contract.Should().NotBeNull();
        contract!.PropertyId.Should().Be(property.Id);
        contract.ContractDate.Should().Be(contractModel.ContractDate);
        contract.ContractTypeId.Should().Be(contractModel.ContractTypeId);
        contract.FinalPriceOrRent.Should().Be(contractModel.FinalPriceOrRent);
        
        // Verify client was created
        contract.Client.Should().NotBeNull();
        contract.Client!.Name.Should().Be(contractModel.Client!.Name);
        contract.Client.IsLegalEntity.Should().Be(contractModel.Client.IsLegalEntity);
        
        if (contractModel.Client.IsLegalEntity)
        {
            contract.Client.UIC.Should().Be(contractModel.Client.UIC);
            contract.Client.RepresentativeOfficeName.Should().Be(contractModel.Client.RepresentativeOfficeName);
        }
        else
        {
            contract.Client.IdentificationNumber.Should().Be(contractModel.Client.IdentificationNumber);
            contract.Client.IdCardNumber.Should().Be(contractModel.Client.IdCardNumber);
        }
        
        // Verify property status was updated
        await dbContext.Entry(property).ReloadAsync();
        property.PropertyStatusId.Should().Be(3); // Продаден
    }

    [Fact]
    public async Task GetContractByIdAsync_OnExistingContract_ShouldReturnCorrectContract()
    {
        // Arrange
        using var scope = this.webApplicationFactory.Services.CreateScope();
        var contractService = scope.ServiceProvider.GetRequiredService<IContractService>();
        var dbContext = scope.ServiceProvider.GetRequiredService<RealEstateDbContext>();

        // Get property and create contract
        var property = await dbContext.Properties.FirstOrDefaultAsync();
        var contractModel = CreateRentalContractModel(property.Id);
        var contractId = await contractService.CreateAsync(contractModel);

        // Act
        var result = await contractService.GetByIdAsync(contractId);

        // Assert
        result.Should().NotBeNull();
        result.PropertyId.Should().Be(property.Id);
        result.ContractDate.Should().Be(contractModel.ContractDate);
        result.StartDate.Should().Be(contractModel.StartDate);
        result.ExpiryDate.Should().Be(contractModel.ExpiryDate);
        result.FinalPriceOrRent.Should().Be(contractModel.FinalPriceOrRent);
        result.MonthlyRent.Should().Be(contractModel.MonthlyRent);
        result.SecurityDeposit.Should().Be(contractModel.SecurityDeposit);
        
        // Check client details
        result.Client.Should().NotBeNull();
        result.Client!.Name.Should().Be(contractModel.Client!.Name);
        result.Client.Address.Should().Be(contractModel.Client.Address);
        
        // Check landlord details
        result.LandlordOrSeller.Should().NotBeNull();
        result.LandlordOrSeller!.Name.Should().Be(contractModel.LandlordOrSeller!.Name);
    }

    [Fact]
    public async Task UpdateContractAsync_OnExistingContract_ShouldUpdateContractDetails()
    {
        // Arrange
        using var scope = this.webApplicationFactory.Services.CreateScope();
        var contractService = scope.ServiceProvider.GetRequiredService<IContractService>();
        var dbContext = scope.ServiceProvider.GetRequiredService<RealEstateDbContext>();

        // Get property and create contract
        var property = await dbContext.Properties.FirstOrDefaultAsync();
        var contractModel = CreateRentalContractModel(property.Id);
        var contractId = await contractService.CreateAsync(contractModel);

        // Create updated model
        var updatedModel = CreateRentalContractModel(property.Id);
        updatedModel.MonthlyRent = 1200m;
        updatedModel.SecurityDeposit = 2400m;
        updatedModel.FinalPriceOrRent = 14400m;
        updatedModel.PaymentTerms = "Плащане до 5-то число на месеца";
        updatedModel.Client!.Name = "Обновено Име на Наемател";
        updatedModel.Client.PhoneNumber = 0899876543;

        // Act
        await contractService.UpdateAsync(contractId, updatedModel);

        // Assert
        var updatedContract = await contractService.GetByIdAsync(contractId);
        
        updatedContract.Should().NotBeNull();
        updatedContract.MonthlyRent.Should().Be(updatedModel.MonthlyRent);
        updatedContract.SecurityDeposit.Should().Be(updatedModel.SecurityDeposit);
        updatedContract.FinalPriceOrRent.Should().Be(updatedModel.FinalPriceOrRent);
        updatedContract.PaymentTerms.Should().Be(updatedModel.PaymentTerms);
        
        updatedContract.Client.Should().NotBeNull();
        updatedContract.Client!.Name.Should().Be(updatedModel.Client!.Name);
        updatedContract.Client.PhoneNumber.Should().Be(updatedModel.Client.PhoneNumber);
    }

    [Fact]
    public async Task DeleteContractAsync_OnExistingContract_ShouldDeleteContractAndUpdatePropertyStatus()
    {
        // Arrange
        using var scope = this.webApplicationFactory.Services.CreateScope();
        var contractService = scope.ServiceProvider.GetRequiredService<IContractService>();
        var dbContext = scope.ServiceProvider.GetRequiredService<RealEstateDbContext>();

        // Get property and create contract
        var property = await dbContext.Properties.FirstOrDefaultAsync();
        var contractModel = CreateRentalContractModel(property.Id);
        var contractId = await contractService.CreateAsync(contractModel);

        // Verify property status is "Нает"
        await dbContext.Entry(property).ReloadAsync();
        property.PropertyStatusId.Should().Be(2);

        // Act
        var result = await contractService.DeleteAsync(contractId);

        // Assert
        result.Succeeded.Should().BeTrue();
        
        // Verify contract is deleted
        var exists = await contractService.ExistsAsync(contractId);
        exists.Should().BeFalse();
        
        // Verify property status is reset to "Свободен"
        await dbContext.Entry(property).ReloadAsync();
        property.PropertyStatusId.Should().Be(1);
    }

    [Fact]
    public async Task GetAllContractsAsync_WhenContractsExist_ShouldReturnAllUserContracts()
    {
        // Arrange
        using var scope = this.webApplicationFactory.Services.CreateScope();
        var contractService = scope.ServiceProvider.GetRequiredService<IContractService>();
        var dbContext = scope.ServiceProvider.GetRequiredService<RealEstateDbContext>();

        // Clear existing contracts to start fresh
        var contracts = await dbContext.Contracts.ToListAsync();
        dbContext.Contracts.RemoveRange(contracts);
        await dbContext.SaveChangesAsync();

        // Get properties
        var properties = await dbContext.Properties.Take(2).ToListAsync();
        
        // Create two contracts
        var rentalContractModel = CreateRentalContractModel(properties[0].Id);
        var saleContractModel = CreateSaleContractModel(properties[1].Id);
        
        await contractService.CreateAsync(rentalContractModel);
        await contractService.CreateAsync(saleContractModel);

        // Act
        var allContracts = await contractService.GetAllAsync();

        // Assert
        allContracts.Should().NotBeNull();
        allContracts.Should().HaveCount(2);
        
        // Verify contract types
        var contractTypes = allContracts.Select(c => c.ContractTypeName).ToList();
        contractTypes.Should().Contain("За наемане");
        contractTypes.Should().Contain("За продажба");
    }

    [Fact]
    public async Task CreateContractWithLegalEntityClient_ShouldStoreCorrectInformation()
    {
        // Arrange
        using var scope = this.webApplicationFactory.Services.CreateScope();
        var contractService = scope.ServiceProvider.GetRequiredService<IContractService>();
        var dbContext = scope.ServiceProvider.GetRequiredService<RealEstateDbContext>();
        
        var property = await dbContext.Properties.FirstOrDefaultAsync();
        property.Should().NotBeNull();
        
        // Create a contract with a legal entity as client
        var contractModel = new ContractFormModel
        {
            PropertyId = property.Id,
            ContractDate = DateTime.Today,
            StartDate = DateTime.Today.AddDays(1),
            ExpiryDate = DateTime.Today.AddMonths(6),
            ContractTypeId = 1, // За наемане
            MonthlyRent = 1500m,
            SecurityDeposit = 3000m,
            FinalPriceOrRent = 9000m,
            PaymentMethodId = 1,
            PaymentTerms = "Плащане до 5-то число на месеца",
            Client = new ClientModel
            {
                IsLegalEntity = true,
                Name = "Бизнес Решения ООД",
                Address = "гр. София, бул. България 102, офис 15",
                PhoneNumber = 0888999888,
                UIC = "204567891",
                RepresentativeOfficeName = "Димитър Колев Петров"
            },
            LandlordOrSeller = new LandlordOrSellerModel
            {
                IsLegalEntity = false,
                Name = "Иван Стоянов Димитров",
                Address = "гр. София, ул. Искър 12",
                PhoneNumber = 0899111222,
                IdentificationNumber = 720101505, // Changed to smaller value that fits in int
                IdCardNumber = "456789123",
                IssuedOn = DateTime.Today.AddYears(-1),
                IssuedBy = "МВР София"
            }
        };
        
        // Act
        var contractId = await contractService.CreateAsync(contractModel);
        
        // Assert
        var contract = await dbContext.Contracts
            .Include(c => c.Client)
            .FirstOrDefaultAsync(c => c.Id == contractId);
        
        contract.Should().NotBeNull();
        contract!.Client.Should().NotBeNull();
        contract.Client!.IsLegalEntity.Should().BeTrue();
        contract.Client.UIC.Should().Be("204567891");
        contract.Client.RepresentativeOfficeName.Should().Be("Димитър Колев Петров");
        contract.Client.IdentificationNumber.Should().BeNull();
        contract.Client.IdCardNumber.Should().BeNull();
    }
    
    [Fact]
    public async Task ChangeContractType_ShouldUpdatePropertyStatus()
    {
        // Arrange
        using var scope = this.webApplicationFactory.Services.CreateScope();
        var contractService = scope.ServiceProvider.GetRequiredService<IContractService>();
        var dbContext = scope.ServiceProvider.GetRequiredService<RealEstateDbContext>();
        
        // Get a property
        var property = await dbContext.Properties.FirstOrDefaultAsync();
        property.Should().NotBeNull();
        
        // Create a rental contract
        var rentalContractModel = CreateRentalContractModel(property.Id);
        var contractId = await contractService.CreateAsync(rentalContractModel);
        
        // Verify property is marked as rented
        await dbContext.Entry(property).ReloadAsync();
        property.PropertyStatusId.Should().Be(2); // Нает
        
        // Get the contract to update
        var contractToUpdate = await contractService.GetByIdAsync(contractId);
        contractToUpdate.Should().NotBeNull();
        
        // Change the contract type to sale
        var updatedModel = new ContractFormModel
        {
            PropertyId = property.Id,
            ContractDate = contractToUpdate.ContractDate,
            ContractTypeId = 2, // За продажба - Make sure this is 2
            FinalPriceOrRent = 200000m,
            PaymentMethodId = 1,
            PaymentTerms = "Еднократно плащане",
            Client = new ClientModel
            {
                Id = contractToUpdate.Client!.Id,
                IsLegalEntity = contractToUpdate.Client.IsLegalEntity,
                Name = contractToUpdate.Client.Name,
                Address = contractToUpdate.Client.Address,
                PhoneNumber = contractToUpdate.Client.PhoneNumber,
                IdentificationNumber = contractToUpdate.Client.IdentificationNumber,
                IdCardNumber = contractToUpdate.Client.IdCardNumber,
                IssuedOn = contractToUpdate.Client.IssuedOn,
                IssuedBy = contractToUpdate.Client.IssuedBy
            },
            LandlordOrSeller = new LandlordOrSellerModel
            {
                Id = contractToUpdate.LandlordOrSeller!.Id,
                IsLegalEntity = contractToUpdate.LandlordOrSeller.IsLegalEntity,
                Name = contractToUpdate.LandlordOrSeller.Name,
                Address = contractToUpdate.LandlordOrSeller.Address,
                PhoneNumber = contractToUpdate.LandlordOrSeller.PhoneNumber,
                IdentificationNumber = contractToUpdate.LandlordOrSeller.IdentificationNumber,
                IdCardNumber = contractToUpdate.LandlordOrSeller.IdCardNumber,
                IssuedOn = contractToUpdate.LandlordOrSeller.IssuedOn,
                IssuedBy = contractToUpdate.LandlordOrSeller.IssuedBy
            }
        };
        
        // Act
        await contractService.UpdateAsync(contractId, updatedModel);
        
        // Verify directly in database
        var contractInDb = await dbContext.Contracts.FindAsync(contractId);
        
        // Assert
        await dbContext.Entry(property).ReloadAsync();
        property.PropertyStatusId.Should().Be(3); // Продаден
        
        var updatedContract = await contractService.GetByIdAsync(contractId);
        updatedContract.MonthlyRent.Should().BeNull();
        updatedContract.SecurityDeposit.Should().BeNull();
    }

    // Helper methods to create test contract models
    private static ContractFormModel CreateRentalContractModel(int propertyId)
    {
        // Example of rental contract data with Bulgarian naming conventions
        return new ContractFormModel
        {
            PropertyId = propertyId,
            ContractDate = DateTime.Today,
            StartDate = DateTime.Today.AddDays(5),
            ExpiryDate = DateTime.Today.AddYears(1),
            ContractTypeId = 1, // За наемане
            MonthlyRent = 800m,
            SecurityDeposit = 1600m,
            FinalPriceOrRent = 9600m, // Monthly rent * 12
            PaymentMethodId = 1, // Банков превод
            PaymentTerms = "Плащане до 10-то число на месеца",
            AdditionalConditions = "Наемателят няма право да променя интериора без писмено съгласие от наемодателя. Домашни любимци не са позволени.",
            Client = new ClientModel
            {
                IsLegalEntity = false,
                Name = "Петър Иванов Георгиев",
                Address = "гр. София, ж.к. Младост 1, бл. 101, ап. 15",
                PhoneNumber = 0888123456,
                IdentificationNumber = 801010101, // Changed to smaller value that fits in int
                IdCardNumber = "645321789",
                IssuedOn = DateTime.Today.AddYears(-2),
                IssuedBy = "МВР София"
            },
            LandlordOrSeller = new LandlordOrSellerModel
            {
                IsLegalEntity = false,
                Name = "Стефан Петров Атанасов",
                Address = "гр. София, ул. Шипка 25, ап. 10",
                PhoneNumber = 0899123456,
                IdentificationNumber = 750218654, // Changed to smaller value that fits in int
                IdCardNumber = "123456789",
                IssuedOn = DateTime.Today.AddYears(-5),
                IssuedBy = "МВР София"
            }
        };
    }

    private static ContractFormModel CreateSaleContractModel(int propertyId)
    {
        // Example of sale contract data with Bulgarian naming conventions
        return new ContractFormModel
        {
            PropertyId = propertyId,
            ContractDate = DateTime.Today,
            ContractTypeId = 2, // За продажба
            FinalPriceOrRent = 250000m,
            PaymentMethodId = 1, // Банков превод
            PaymentTerms = "Плащане на две вноски - 50% при подписване и 50% при прехвърляне на собствеността",
            AdditionalConditions = "Продавачът е длъжен да предостави всички документи за имота в срок от 5 работни дни. Купувачът поема всички разходи по прехвърлянето.",
            Client = new ClientModel
            {
                IsLegalEntity = true,
                Name = "Инвест Имоти ЕООД",
                Address = "гр. София, бул. Витоша 56, ет. 5",
                PhoneNumber = 0898777666,
                UIC = "203456789",
                RepresentativeOfficeName = "Георги Тодоров Стоянов"
            },
            LandlordOrSeller = new LandlordOrSellerModel
            {
                IsLegalEntity = false,
                Name = "Мария Стоянова Иванова",
                Address = "гр. София, ул. Солунска 15, ап. 8",
                PhoneNumber = 0878555444,
                IdentificationNumber = 651015789, // Changed to smaller value that fits in int
                IdCardNumber = "785412369",
                IssuedOn = DateTime.Today.AddYears(-3),
                IssuedBy = "МВР София"
            }
        };
    }
}