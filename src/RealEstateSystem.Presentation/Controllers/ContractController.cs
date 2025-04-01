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

namespace RealEstateSystem.Presentation.Controllers;

[Authorize(AuthenticationSchemes = CookieAuthenticationDefaults.AuthenticationScheme)]
public class ContractController : Controller
{
    private readonly IContractService contractService;
    private readonly RealEstateDbContext context;

    public ContractController(IContractService contractService, RealEstateDbContext context)
    {
        this.contractService = contractService;
        this.context = context;
    }

    [HttpGet]
    [Route("/contractsIndex")]
    public async Task<IActionResult> Index()
    {
        var contracts = await this.contractService.GetAllContractsAsync();

        var viewModel = contracts.Select(c => new ContractDetailsViewModel
        {
            Id = c.Id,
            PropertyId = c.PropertyId,
            ContractDate = c.ContractDate,
            ExpiryDate = c.ExpiryDate,
            ContractTypeId = c.ContractTypeId,
            ContractTypeName = c.ContractTypeName,
            CounterpartyName = c.CounterpartyName,
            CounterpartyContact = c.CounterpartyContact,
        }).ToList();

        return this.View("ContractsIndex", viewModel);
    }

    // GET: Contract/Details/5
    [HttpGet]
    [Route("/contractDetails/{id}")]
    public async Task<IActionResult> Details(int id)
    {
        // Get the service DTO.
        var serviceModel = await this.contractService.GetContractByIdAsync(id);
        if (serviceModel == null)
        {
            return this.NotFound();
        }

        // Map the service model to the view model.
        var viewModel = new ContractDetailsViewModel
        {
            Id = serviceModel.Id,
            PropertyId = serviceModel.PropertyId,
            ContractDate = serviceModel.ContractDate,
            ExpiryDate = serviceModel.ExpiryDate,
            ContractTypeId = serviceModel.ContractTypeId,
            ContractTypeName = serviceModel.ContractTypeName,
            CounterpartyName = serviceModel.CounterpartyName,
            CounterpartyContact = serviceModel.CounterpartyContact,
        };

        return this.View("ContractDetails", viewModel);
    }

    // GET: Contract/Create?propertyId=5
    [HttpGet("/createContract")]
    public async Task<IActionResult> Create(int propertyId)
    {
        bool hasActiveContract = await this.context.Contracts
            .AnyAsync(c => c.PropertyId == propertyId && c.ExpiryDate > DateTime.UtcNow);

        if (hasActiveContract)
        {
            // Store the error message in TempData
            this.TempData["ContractError"] = "Имате съществуващ договор за този имот, който не е изтекъл.";
            return this.RedirectToAction("Index", "Property"); // Redirect back to properties table
        }

        var property = await this.context.Properties.FindAsync(propertyId);
        if (property == null)
        {
            return this.NotFound();
        }

        this.ViewBag.Property = property;
        this.ViewBag.ContractTypes = await this.context.ContractTypes.ToListAsync();

        return this.View("CreateContract", new ContractDetailsViewModel { PropertyId = propertyId });
    }

    // POST: Contract/Create
    [HttpPost("/createContract")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ContractDetailsViewModel viewModel)
    {
        var activeContract = await this.context.Contracts
            .Where(c => c.PropertyId == viewModel.PropertyId && c.ExpiryDate > DateTime.Now)
            .FirstOrDefaultAsync();

        if (activeContract != null)
        {
            // If active contract exists, redirect back to GET with proper error
            var property = await this.context.Properties.FindAsync(viewModel.PropertyId);
            if (property == null)
            {
                return this.NotFound();
            }

            this.ViewBag.ActiveContract = activeContract;
            this.ViewBag.Property = property;
            return this.View("CreateContract", viewModel);
        }

        if (this.ModelState.IsValid)
        {
            // Map view model to service model.
            var serviceModel = new ContractModel
            {
                // Note: Id is not set since it's new.
                PropertyId = viewModel.PropertyId,
                ContractDate = viewModel.ContractDate,
                ExpiryDate = viewModel.ExpiryDate,
                ContractTypeId = viewModel.ContractTypeId,
                CounterpartyName = viewModel.CounterpartyName,
                CounterpartyContact = viewModel.CounterpartyContact,
            };

            await this.contractService.CreateContractAsync(serviceModel);
            return this.RedirectToAction("Index", "Property", new { id = viewModel.PropertyId });
        }

        this.ViewBag.ContractTypes = await this.context.ContractTypes.ToListAsync();
        return this.View("CreateContract", viewModel);
    }

    // GET: Contract/Edit/5
    [HttpGet("/editContract/{id}")]
    public async Task<IActionResult> Edit(int id)
    {
        var serviceModel = await this.contractService.GetContractByIdAsync(id);
        if (serviceModel == null)
        {
            return this.NotFound();
        }

        // Map service model to view model.
        var viewModel = new ContractDetailsViewModel
        {
            Id = serviceModel.Id,
            PropertyId = serviceModel.PropertyId,
            ContractDate = serviceModel.ContractDate,
            ExpiryDate = serviceModel.ExpiryDate,
            ContractTypeId = serviceModel.ContractTypeId,
            ContractTypeName = serviceModel.ContractTypeName,
            CounterpartyName = serviceModel.CounterpartyName,
            CounterpartyContact = serviceModel.CounterpartyContact,
        };

        this.ViewBag.ContractTypes = await this.context.ContractTypes.ToListAsync();
        return this.View("EditContract", viewModel);
    }

    // POST: Contract/Edit/5
    [HttpPost("/editContract/{id}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, ContractDetailsViewModel viewModel)
    {
        if (id != viewModel.Id)
        {
            return this.NotFound();
        }

        if (this.ModelState.IsValid)
        {
            // Map view model to service model.
            var serviceModel = new ContractModel
            {
                Id = viewModel.Id,
                PropertyId = viewModel.PropertyId,
                ContractDate = viewModel.ContractDate,
                ExpiryDate = viewModel.ExpiryDate,
                ContractTypeId = viewModel.ContractTypeId,
                CounterpartyName = viewModel.CounterpartyName,
                CounterpartyContact = viewModel.CounterpartyContact,
            };

            await this.contractService.UpdateContractAsync(serviceModel);
            return this.RedirectToAction("Details", new { id = viewModel.Id });
        }

        this.ViewBag.ContractTypes = await this.context.ContractTypes.ToListAsync();
        return this.View(viewModel);
    }

    // GET: Contract/Delete/5
    [HttpGet("/Delete/{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var serviceModel = await this.contractService.GetContractByIdAsync(id);
        if (serviceModel == null)
        {
            return this.NotFound();
        }

        // Map service model to view model.
        var viewModel = new ContractDetailsViewModel
        {
            Id = serviceModel.Id,
            PropertyId = serviceModel.PropertyId,
            ContractDate = serviceModel.ContractDate,
            ExpiryDate = serviceModel.ExpiryDate,
            ContractTypeId = serviceModel.ContractTypeId,
            ContractTypeName = serviceModel.ContractTypeName,
            CounterpartyName = serviceModel.CounterpartyName,
            CounterpartyContact = serviceModel.CounterpartyContact,
        };

        return this.View(viewModel);
    }

    // POST: Contract/Delete/5
    [HttpPost("/Delete/{id}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        await this.contractService.DeleteContractAsync(id);
        return this.RedirectToAction("Index", "Property");
    }
}