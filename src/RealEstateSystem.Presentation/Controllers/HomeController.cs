using System.Diagnostics;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using RealEstateSystem.Presentation.Models;
using RealEstateSystem.Services.Common.Contracts;
using RealEstateSystem.Services.Common.Models;

namespace RealEstateSystem.Presentation.Controllers;

public class HomeController : Controller
{
    private readonly IEmailService emailService;
    private readonly ILogger<HomeController> logger;

    public HomeController(
        IEmailService emailService,
        ILogger<HomeController> logger)
    {
        this.emailService = emailService;
        this.logger = logger;
    }

    [HttpGet("/")]
    [Authorize(AuthenticationSchemes = CookieAuthenticationDefaults.AuthenticationScheme)]
    [AllowAnonymous]
    public IActionResult Index()
    {
        var viewModel = new IndexViewModel
        {
            Title = "Index Title",
            Name = "PEsho",
        };

        this.ViewBag.Message = "Welcome to RealEstateSystem!!";

        //return this.Ok(emailSent);

        return this.View(viewModel);
    }

    [HttpGet("/BasicForms1")]
    public IActionResult BasicForms1()
    {
        return this.View();
    }

    public IActionResult Buttons()
    {
        return this.RedirectToPage("Buttons");
    }

    public IActionResult Typography1()
    {
        return this.RedirectToPage("/Typography1");
    }

    public IActionResult BasicTables()
    {
        return this.RedirectToPage("/Tables/BasicTables");
    }

    public async Task<IActionResult> Login()
    {
        return this.View();
    }

    public async Task<IActionResult> Register()
    {
        return this.View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return this.View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? this.HttpContext.TraceIdentifier });
    }
}