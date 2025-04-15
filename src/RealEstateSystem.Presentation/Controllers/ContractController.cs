using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using RealEstateSystem.Data;
using RealEstateSystem.Presentation.Models;
using RealEstateSystem.Services.Contract.Contract;
using RealEstateSystem.Services.Contract.Models;
using RealEstateSystem.Services.Identity.Constants;
using RealEstateSystem.Services.PdfExport.Contract;
using RealEstateSystem.Services.Property.Contract;

namespace RealEstateSystem.Presentation.Controllers;

[Authorize(Roles = nameof(DefaultRoles.PropertyManager), AuthenticationSchemes = CookieAuthenticationDefaults.AuthenticationScheme)]
public class ContractController : Controller
{
    private readonly IContractService contractService;
    private readonly IPropertyService propertyService;
    private readonly IPdfExportService pdfExportService;
    private readonly int pageSize = 10;

    public ContractController(
        IContractService contractService,
        IPropertyService propertyService,
        IPdfExportService pdfExportService)
    {
        this.contractService = contractService;
        this.propertyService = propertyService;
        this.pdfExportService = pdfExportService;
    }

    [HttpGet("contract/index")]
    public async Task<IActionResult> Index(int page = 1)
    {
        var contracts = await this.contractService.GetAllAsync();

        var contractList = contracts.ToList();
        var totalItems = contractList.Count;

        var pagedContracts = contracts
            .Skip((page - 1) * this.pageSize)
            .Take(this.pageSize)
            .ToList();

        var viewModels = pagedContracts.Select(c => new ContractIndexViewModel
        {
            Id = c.Id,
            PropertyName = c.PropertyName,
            ContractDate = c.ContractDate,
            ExpiryDate = c.ExpiryDate,
            ContractTypeName = c.ContractTypeName,
            ClientName = c.ClientName,
            FinalPriceOrRent = c.FinalPriceOrRent,
        }).ToList();

        var model = new ContractListViewModel
        {
            Contracts = viewModels,
            PagingInfo = new PagingInfo
            {
                CurrentPage = page,
                ItemsPerPage = this.pageSize,
                TotalItems = totalItems,
            },
        };
        return this.View(model);
    }

    // GET: Contracts/Details/5
    [HttpGet("contract/details")]
    public async Task<IActionResult> Details(int id)
    {
        var exists = await this.contractService.ExistsAsync(id);
        if (!exists)
        {
            return this.NotFound();
        }

        var contractModel = await this.contractService.GetByIdAsync(id);
        var viewModel = new ContractDetailsViewModel
        {
            Id = contractModel.Id,
            PropertyName = contractModel.PropertyName,
            ContractDate = contractModel.ContractDate,
            StartDate = contractModel.StartDate,
            ExpiryDate = contractModel.ExpiryDate,
            ContractTypeName = contractModel.ContractTypeName,
            MonthlyRent = contractModel.MonthlyRent,
            SecurityDeposit = contractModel.SecurityDeposit,
            FinalPriceOrRent = contractModel.FinalPriceOrRent,
            PaymentMethodId = contractModel.PaymentMethodId,
            PaymentMethodName = contractModel.PaymentMethodName,
            PaymentTerms = contractModel.PaymentTerms,
            AdditionalConditions = contractModel.AdditionalConditions,
            Client = new ClientViewModel
            {
                Id = contractModel.Client!.Id,
                IsLegalEntity = contractModel.Client.IsLegalEntity,
                EntityTypeId = contractModel.Client.IsLegalEntity ? 1 : 0,
                // Common fields
                Name = contractModel.Client.Name,
                Address = contractModel.Client.Address,
                PhoneNumber = contractModel.Client.PhoneNumber,
                // Natural person fields
                IdentificationNumber = contractModel.Client.IdentificationNumber,
                IdCardNumber = contractModel.Client.IdCardNumber,
                IssuedOn = contractModel.Client.IssuedOn,
                IssuedBy = contractModel.Client.IssuedBy,
                // Legal entity fields
                UIC = contractModel.Client.UIC,
                RepresentativeOfficeName = contractModel.Client.RepresentativeOfficeName,
            },
            LandlordOrSeller = new LandlordOrSellerViewModel
            {
                Id = contractModel.LandlordOrSeller!.Id,
                IsLegalEntity = contractModel.LandlordOrSeller.IsLegalEntity,
                EntityTypeId = contractModel.LandlordOrSeller.IsLegalEntity ? 1 : 0,
                // Common fields
                Name = contractModel.LandlordOrSeller.Name,
                Address = contractModel.LandlordOrSeller.Address,
                PhoneNumber = contractModel.LandlordOrSeller.PhoneNumber,
                // Natural person fields
                IdentificationNumber = contractModel.LandlordOrSeller.IdentificationNumber,
                IdCardNumber = contractModel.LandlordOrSeller.IdCardNumber,
                IssuedOn = contractModel.LandlordOrSeller.IssuedOn,
                IssuedBy = contractModel.LandlordOrSeller.IssuedBy,
                // Legal entity fields
                UIC = contractModel.LandlordOrSeller.UIC,
                RepresentativeOfficeName = contractModel.LandlordOrSeller.RepresentativeOfficeName,
            },
        };

        return this.View(viewModel);
    }

    // GET: Contracts/Create
    [HttpGet("contract/create")]
    public async Task<IActionResult> Create(int? propertyId = null)
    {
        await this.PrepareViewDataForFormAsync(propertyId);

        var viewModel = new ContractFormViewModel
        {
            ContractDate = DateTime.Today,
            Client = new ClientViewModel
            {
                IsLegalEntity = false,
                EntityTypeId = 0, // Default to natural person
            },
            LandlordOrSeller = new LandlordOrSellerViewModel
            {
                IsLegalEntity = false,
                EntityTypeId = 0, // Default to natural person
            },
        };

        if (propertyId.HasValue)
        {
            viewModel.PropertyId = propertyId.Value;
        }

        return this.View(viewModel);
    }

    // POST: Contracts/Create
    [HttpPost("contract/create")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ContractFormViewModel viewModel)
    {
        // Set IsLegalEntity based on the EntityTypeId
        if (viewModel.Client != null)
        {
            viewModel.Client.IsLegalEntity = viewModel.Client.EntityTypeId == 1;
        }

        if (viewModel.LandlordOrSeller != null)
        {
            viewModel.LandlordOrSeller.IsLegalEntity = viewModel.LandlordOrSeller.EntityTypeId == 1;
        }

        if (!this.ModelState.IsValid)
        {
            await this.PrepareViewDataForFormAsync(viewModel.PropertyId);
            return this.View(viewModel);
        }

        try
        {
            // Map the view model to the service model
            var serviceModel = new ContractFormModel
            {
                PropertyId = viewModel.PropertyId,
                ContractDate = viewModel.ContractDate,
                StartDate = viewModel.StartDate,
                ExpiryDate = viewModel.ExpiryDate,
                ContractTypeId = viewModel.ContractTypeId,
                FinalPriceOrRent = viewModel.FinalPriceOrRent,
                PaymentMethodId = viewModel.PaymentMethodId,
                PaymentTerms = viewModel.PaymentTerms,
                AdditionalConditions = viewModel.AdditionalConditions,
                Client = new ClientModel
                {
                    Id = viewModel.Client!.Id,
                    IsLegalEntity = viewModel.Client.IsLegalEntity,
                    // Common fields
                    Name = viewModel.Client.Name,
                    Address = viewModel.Client.Address,
                    PhoneNumber = viewModel.Client.PhoneNumber,
                },
                LandlordOrSeller = new LandlordOrSellerModel
                {
                    Id = viewModel.LandlordOrSeller!.Id,
                    IsLegalEntity = viewModel.LandlordOrSeller.IsLegalEntity,
                    // Common fields
                    Name = viewModel.LandlordOrSeller.Name,
                    Address = viewModel.LandlordOrSeller.Address,
                    PhoneNumber = viewModel.LandlordOrSeller.PhoneNumber,
                },
            };

            // Only set rental fields if the contract type is for rent
            var contractTypes = await this.contractService.GetContractTypesAsync();
            var selectedContractType = contractTypes.FirstOrDefault(ct => ct.Id == viewModel.ContractTypeId);

            if (selectedContractType?.Name?.Contains("За наемане") == true)
            {
                serviceModel.MonthlyRent = viewModel.MonthlyRent;
                serviceModel.SecurityDeposit = viewModel.SecurityDeposit;
            }

            if (viewModel.Client.IsLegalEntity)
            {
                // Legal entity fields
                serviceModel.Client.UIC = viewModel.Client.UIC;
                serviceModel.Client.RepresentativeOfficeName = viewModel.Client.RepresentativeOfficeName;
            }
            else
            {
                // Natural person fields
                serviceModel.Client.IdentificationNumber = viewModel.Client.IdentificationNumber;
                serviceModel.Client.IdCardNumber = viewModel.Client.IdCardNumber;
                serviceModel.Client.IssuedOn = viewModel.Client.IssuedOn;
                serviceModel.Client.IssuedBy = viewModel.Client.IssuedBy;
            }

            if (viewModel.LandlordOrSeller.IsLegalEntity)
            {
                // Legal entity fields
                serviceModel.LandlordOrSeller.UIC = viewModel.LandlordOrSeller.UIC;
                serviceModel.LandlordOrSeller.RepresentativeOfficeName = viewModel.LandlordOrSeller.RepresentativeOfficeName;
            }
            else
            {
                // Natural person fields
                serviceModel.LandlordOrSeller.IdentificationNumber = viewModel.LandlordOrSeller.IdentificationNumber;
                serviceModel.LandlordOrSeller.IdCardNumber = viewModel.LandlordOrSeller.IdCardNumber;
                serviceModel.LandlordOrSeller.IssuedOn = viewModel.LandlordOrSeller.IssuedOn;
                serviceModel.LandlordOrSeller.IssuedBy = viewModel.LandlordOrSeller.IssuedBy;
            }

            await this.contractService.CreateAsync(serviceModel);
            return this.RedirectToAction(nameof(this.Index));
        }
        catch (Exception ex)
        {
            this.ModelState.AddModelError(string.Empty, $"Error creating contract: {ex.Message}");
            await this.PrepareViewDataForFormAsync(viewModel.PropertyId);
            return this.View(viewModel);
        }
    }

    // GET: Contracts/Edit/5
    [HttpGet("contract/edit/{id}")]
    public async Task<IActionResult> Edit(int id)
    {
        var exists = await this.contractService.ExistsAsync(id);
        if (!exists)
        {
            return this.NotFound();
        }

        var contractModel = await this.contractService.GetByIdAsync(id);

        var viewModel = new ContractFormViewModel
        {
            PropertyId = contractModel.PropertyId,
            ContractDate = contractModel.ContractDate,
            StartDate = contractModel.StartDate,
            ExpiryDate = contractModel.ExpiryDate,
            ContractTypeId = contractModel.ContractTypeId,
            MonthlyRent = contractModel.MonthlyRent,
            SecurityDeposit = contractModel.SecurityDeposit,
            FinalPriceOrRent = contractModel.FinalPriceOrRent,
            PaymentMethodId = contractModel.PaymentMethodId,
            PaymentTerms = contractModel.PaymentTerms,
            AdditionalConditions = contractModel.AdditionalConditions,
            Client = new ClientViewModel
            {
                Id = contractModel.Client!.Id,
                IsLegalEntity = contractModel.Client.IsLegalEntity,
                EntityTypeId = contractModel.Client.IsLegalEntity ? 1 : 0, // Set EntityTypeId based on IsLegalEntity
                // Common fields
                Name = contractModel.Client.Name,
                Address = contractModel.Client.Address,
                PhoneNumber = contractModel.Client.PhoneNumber,
                // Natural person fields
                IdentificationNumber = contractModel.Client.IdentificationNumber,
                IdCardNumber = contractModel.Client.IdCardNumber,
                IssuedOn = contractModel.Client.IssuedOn,
                IssuedBy = contractModel.Client.IssuedBy,
                // Legal entity fields
                UIC = contractModel.Client.UIC,
                RepresentativeOfficeName = contractModel.Client.RepresentativeOfficeName,
            },
            LandlordOrSeller = new LandlordOrSellerViewModel
            {
                Id = contractModel.LandlordOrSeller!.Id,
                IsLegalEntity = contractModel.LandlordOrSeller.IsLegalEntity,
                EntityTypeId = contractModel.LandlordOrSeller.IsLegalEntity ? 1 : 0, // Set EntityTypeId based on IsLegalEntity
                // Common fields
                Name = contractModel.LandlordOrSeller.Name,
                Address = contractModel.LandlordOrSeller.Address,
                PhoneNumber = contractModel.LandlordOrSeller.PhoneNumber,
                // Natural person fields
                IdentificationNumber = contractModel.LandlordOrSeller.IdentificationNumber,
                IdCardNumber = contractModel.LandlordOrSeller.IdCardNumber,
                IssuedOn = contractModel.LandlordOrSeller.IssuedOn,
                IssuedBy = contractModel.LandlordOrSeller.IssuedBy,
                // Legal entity fields
                UIC = contractModel.LandlordOrSeller.UIC,
                RepresentativeOfficeName = contractModel.LandlordOrSeller.RepresentativeOfficeName,
            },
        };

        await this.PrepareViewDataForFormAsync(viewModel.PropertyId);
        return this.View(viewModel);
    }

    // POST: Contracts/Edit/5
    [HttpPost("contract/edit/{id}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, ContractFormViewModel viewModel)
    {
        var exists = await this.contractService.ExistsAsync(id);
        if (!exists)
        {
            return this.NotFound();
        }

        // Set IsLegalEntity based on the EntityTypeId
        if (viewModel.Client != null)
        {
            viewModel.Client.IsLegalEntity = viewModel.Client.EntityTypeId == 1;
        }

        if (viewModel.LandlordOrSeller != null)
        {
            viewModel.LandlordOrSeller.IsLegalEntity = viewModel.LandlordOrSeller.EntityTypeId == 1;
        }

        if (!this.ModelState.IsValid)
        {
            await this.PrepareViewDataForFormAsync(viewModel.PropertyId);
            return this.View(viewModel);
        }

        try
        {
            // Map the view model to the service model
            var serviceModel = new ContractFormModel
            {
                PropertyId = viewModel.PropertyId,
                ContractDate = viewModel.ContractDate,
                StartDate = viewModel.StartDate,
                ExpiryDate = viewModel.ExpiryDate,
                ContractTypeId = viewModel.ContractTypeId,
                FinalPriceOrRent = viewModel.FinalPriceOrRent,
                PaymentMethodId = viewModel.PaymentMethodId,
                PaymentTerms = viewModel.PaymentTerms,
                AdditionalConditions = viewModel.AdditionalConditions,
                Client = new ClientModel
                {
                    Id = viewModel.Client!.Id,
                    IsLegalEntity = viewModel.Client.IsLegalEntity,
                    // Common fields
                    Name = viewModel.Client.Name,
                    Address = viewModel.Client.Address,
                    PhoneNumber = viewModel.Client.PhoneNumber,
                },
                LandlordOrSeller = new LandlordOrSellerModel
                {
                    Id = viewModel.LandlordOrSeller!.Id,
                    IsLegalEntity = viewModel.LandlordOrSeller.IsLegalEntity,
                    // Common fields
                    Name = viewModel.LandlordOrSeller.Name,
                    Address = viewModel.LandlordOrSeller.Address,
                    PhoneNumber = viewModel.LandlordOrSeller.PhoneNumber,
                },
            };

            // Only set rental fields if the contract type is for rent
            var contractTypes = await this.contractService.GetContractTypesAsync();
            var selectedContractType = contractTypes.FirstOrDefault(ct => ct.Id == viewModel.ContractTypeId);

            if (selectedContractType?.Name?.Contains("За наемане") == true)
            {
                serviceModel.MonthlyRent = viewModel.MonthlyRent;
                serviceModel.SecurityDeposit = viewModel.SecurityDeposit;
            }

            if (viewModel.Client.IsLegalEntity)
            {
                // Legal entity fields
                serviceModel.Client.UIC = viewModel.Client.UIC;
                serviceModel.Client.RepresentativeOfficeName = viewModel.Client.RepresentativeOfficeName;
            }
            else
            {
                // Natural person fields
                serviceModel.Client.IdentificationNumber = viewModel.Client.IdentificationNumber;
                serviceModel.Client.IdCardNumber = viewModel.Client.IdCardNumber;
                serviceModel.Client.IssuedOn = viewModel.Client.IssuedOn;
                serviceModel.Client.IssuedBy = viewModel.Client.IssuedBy;
            }

            if (viewModel.LandlordOrSeller.IsLegalEntity)
            {
                // Legal entity fields
                serviceModel.LandlordOrSeller.UIC = viewModel.LandlordOrSeller.UIC;
                serviceModel.LandlordOrSeller.RepresentativeOfficeName = viewModel.LandlordOrSeller.RepresentativeOfficeName;
            }
            else
            {
                // Natural person fields
                serviceModel.LandlordOrSeller.IdentificationNumber = viewModel.LandlordOrSeller.IdentificationNumber;
                serviceModel.LandlordOrSeller.IdCardNumber = viewModel.LandlordOrSeller.IdCardNumber;
                serviceModel.LandlordOrSeller.IssuedOn = viewModel.LandlordOrSeller.IssuedOn;
                serviceModel.LandlordOrSeller.IssuedBy = viewModel.LandlordOrSeller.IssuedBy;
            }

            await this.contractService.UpdateAsync(id, serviceModel);
            return this.RedirectToAction(nameof(this.Index));
        }
        catch (Exception ex)
        {
            this.ModelState.AddModelError(string.Empty, $"Error updating contract: {ex.Message}");
            await this.PrepareViewDataForFormAsync(viewModel.PropertyId);
            return this.View(viewModel);
        }
    }

    [HttpDelete("contract/{id}")]
    public async Task<IActionResult> ConfirmDelete(int id)
    {
        return this.Ok(await this.contractService.DeleteAsync(id));
    }

    [HttpGet("contract/pdf/{id}")]
    public async Task<IActionResult> GeneratePdf(int id)
    {
        var exists = await this.contractService.ExistsAsync(id);
        if (!exists)
        {
            return this.NotFound();
        }

        try
        {
            var pdfBytes = await this.pdfExportService.GenerateContractPdfAsync(id);
            // Get the contract details to use in the file name
            var contractDetails = await this.contractService.GetByIdAsync(id);
            var fileName = $"Contract_{contractDetails.PropertyName}_{contractDetails.ContractDate:yyyyMMdd}.pdf";

            return this.File(pdfBytes, "application/pdf", fileName);
        }
        catch (Exception ex)
        {
            // Log the error
            return this.StatusCode(500, $"Error generating PDF: {ex.Message}");
        }
    }

    private async Task PrepareViewDataForFormAsync(int? propertyId = null)
    {
        // Get contract types for dropdown
        var contractTypes = await this.contractService.GetContractTypesAsync();
        var contractTypeViewModels = contractTypes.Select(ct => new ContractTypeViewModel
        {
            Id = ct.Id,
            Name = ct.Name,
        });

        this.ViewData["ContractTypeId"] = new SelectList(contractTypeViewModels, "Id", "Name");

        // Get entity types for dropdowns
        var entityTypes = await this.contractService.GetEntityTypesAsync();
        var entityTypeViewModels = entityTypes.Select(et => new EntityTypeViewModel
        {
            Id = et.Id,
            Name = et.Name,
        });

        this.ViewData["EntityTypeId"] = new SelectList(entityTypeViewModels, "Id", "Name");

        var paymentMethods = await this.contractService.GetPaymentMethodsAsync();
        var paymentMethodViewModels = paymentMethods.Select(pm => new PaymentMethodViewModel
        {
            Id = pm.Id,
            Name = pm.Name,
        });

        this.ViewData["PaymentMethodId"] = new SelectList(paymentMethodViewModels, "Id", "Name");

        // Get available properties for the current user
        var properties = await this.propertyService.GetAllForDropdownAsync();
        this.ViewData["PropertyId"] = new SelectList(properties, "Id", "Name", propertyId);
    }
}