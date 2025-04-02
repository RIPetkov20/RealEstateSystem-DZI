using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using RealEstateSystem.Data;
using RealEstateSystem.Presentation.Models;
using RealEstateSystem.Services.Contract.Contract;
using RealEstateSystem.Services.Contract.Internal;
using RealEstateSystem.Services.Contract.Models;
using RealEstateSystem.Services.Property.Contract;

namespace RealEstateSystem.Presentation.Controllers;

[Authorize(AuthenticationSchemes = CookieAuthenticationDefaults.AuthenticationScheme)]
public class ContractController : Controller
{
    private readonly IContractService contractService;
    private readonly IPropertyService propertyService;

    public ContractController(
        IContractService contractService,
        IPropertyService propertyService)
    {
        this.contractService = contractService;
        this.propertyService = propertyService;
    }

    // GET: Contracts
    [HttpGet("contract/index")]
    public async Task<IActionResult> Index()
    {
        var contracts = await this.contractService.GetAllAsync();
        return this.View(contracts);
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

        var contract = await this.contractService.GetByIdAsync(id);
        return this.View(contract);
    }

    // GET: Contracts/Create
    [HttpGet("contract/create")]
    public async Task<IActionResult> Create(int? propertyId = null)
    {
        await this.PrepareViewDataForFormAsync(propertyId);

        var model = new ContractFormModel
        {
            ContractDate = DateTime.Today,
            Client = new ClientModel(),
            LandlordOrSeller = new LandlordOrSellerModel(),
        };

        if (propertyId.HasValue)
        {
            model.PropertyId = propertyId.Value;
        }

        return this.View(model);
    }

    // POST: Contracts/Create
    [HttpPost("contract/create")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ContractFormModel model)
    {
        if (!this.ModelState.IsValid)
        {
            await this.PrepareViewDataForFormAsync(model.PropertyId);
            return this.View(model);
        }

        try
        {
            await this.contractService.CreateAsync(model);
            return this.RedirectToAction(nameof(this.Index));
        }
        catch (Exception ex)
        {
            this.ModelState.AddModelError(string.Empty, $"Error creating contract: {ex.Message}");
            await this.PrepareViewDataForFormAsync(model.PropertyId);
            return this.View(model);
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

        var contractDetails = await this.contractService.GetByIdAsync(id);

        var model = new ContractFormModel
        {
            PropertyId = contractDetails.PropertyId,
            ContractDate = contractDetails.ContractDate,
            StartDate = contractDetails.StartDate,
            ExpiryDate = contractDetails.ExpiryDate,
            ContractTypeId = contractDetails.ContractTypeId,
            MonthlyRent = contractDetails.MonthlyRent,
            SecurityDeposit = contractDetails.SecurityDeposit,
            FinalPriceOrRent = contractDetails.FinalPriceOrRent,
            PaymentTerms = contractDetails.PaymentTerms,
            AdditionalConditions = contractDetails.AdditionalConditions,
            Client = contractDetails.Client,
            LandlordOrSeller = contractDetails.LandlordOrSeller,
        };

        await this.PrepareViewDataForFormAsync(model.PropertyId);
        return this.View(model);
    }

    // POST: Contracts/Edit/5
    [HttpPost("contract/edit/{id}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, ContractFormModel model)
    {
        var exists = await this.contractService.ExistsAsync(id);
        if (!exists)
        {
            return this.NotFound();
        }

        if (!this.ModelState.IsValid)
        {
            await this.PrepareViewDataForFormAsync(model.PropertyId);
            return this.View(model);
        }

        try
        {
            await this.contractService.UpdateAsync(id, model);
            return this.RedirectToAction(nameof(this.Index));
        }
        catch (Exception ex)
        {
            this.ModelState.AddModelError(string.Empty, $"Error updating contract: {ex.Message}");
            await this.PrepareViewDataForFormAsync(model.PropertyId);
            return this.View(model);
        }
    }

    // GET: Contracts/Delete/5
    [HttpGet("contract/delete/{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var exists = await this.contractService.ExistsAsync(id);
        if (!exists)
        {
            return this.NotFound();
        }

        var contract = await this.contractService.GetByIdAsync(id);
        return this.View(contract);
    }

    // POST: Contracts/Delete/5
    [HttpPost("contract/delete/{id}")]
    [ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var exists = await this.contractService.ExistsAsync(id);
        if (!exists)
        {
            return this.NotFound();
        }

        try
        {
            await this.contractService.DeleteAsync(id);
            return this.RedirectToAction(nameof(this.Index));
        }
        catch (Exception ex)
        {
            this.ModelState.AddModelError(string.Empty, $"Error deleting contract: {ex.Message}");
            var contract = await this.contractService.GetByIdAsync(id);
            return this.View(contract);
        }
    }

    private async Task PrepareViewDataForFormAsync(int? propertyId = null)
    {
        // Get contract types
        var contractTypes = await this.contractService.GetContractTypesAsync();
        this.ViewData["ContractTypeId"] = new SelectList(contractTypes, "Id", "Name");

        // Get available properties for the current user
        var properties = await this.propertyService.GetAllForDropdownAsync();
        this.ViewData["PropertyId"] = new SelectList(properties, "Id", "Name", propertyId);
    }
}