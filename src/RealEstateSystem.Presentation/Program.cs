using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using RealEstateSystem.Data;
using RealEstateSystem.Presentation;
using RealEstateSystem.Services;
using RealEstateSystem.Services.Identity.Constants;
using RealEstateSystem.Services.Identity.Seeders;

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(
        CookieAuthenticationDefaults.AuthenticationScheme,
        options =>
        {
            options.LoginPath = "/login";
            options.LogoutPath = "/logout";
            options.Cookie.Path = "/";
        });

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy(DefaultPolicies.PropertyManagerPolicy, policyBuilder =>
    {
        policyBuilder.RequireAuthenticatedUser();
        policyBuilder.AddAuthenticationSchemes(CookieAuthenticationDefaults.AuthenticationScheme);
        policyBuilder.RequireRole(DefaultRoles.PropertyManager);
    });
    options.AddPolicy(DefaultPolicies.ClientPolicy, policyBuilder =>
    {
        policyBuilder.RequireAuthenticatedUser();
        policyBuilder.AddAuthenticationSchemes(CookieAuthenticationDefaults.AuthenticationScheme);
        policyBuilder.RequireRole(DefaultRoles.Client);
    });
});

builder.Services.AddControllersWithViews();

builder.Services.AddHttpContextAccessor();

builder.Services.AddData(builder.Configuration);
builder.Services.AddServices(builder.Configuration);
//builder.Services.AddInquiryServices();

builder.Services.AddMvc();

var app = builder.Build();

await app.PrepareAsync();

if (app.Environment.IsDevelopment())
{
    //do nothing
}
else
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
    app.UseHttpsRedirection();
}

app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();

#pragma warning disable SA1013
#pragma warning disable SA1502
#pragma warning disable SA1012
public partial class Program {}
#pragma warning restore SA1012
#pragma warning restore SA1502
#pragma warning restore SA1013