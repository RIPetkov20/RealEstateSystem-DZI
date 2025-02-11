using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using RealEstateSystem.Data;
using RealEstateSystem.Presentation;
using RealEstateSystem.Presentation.Mapping;
using RealEstateSystem.Services;
using RealEstateSystem.Services.Mapping;
//using RealEstateSystem.Services.Mapping;
using RealEstateSystem.Services.Property.Contract;
using RealEstateSystem.Services.Property.Internal;

//using RealEstateSystem.Services.Property.Internal;

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(
        CookieAuthenticationDefaults.AuthenticationScheme,
        options =>
        {
            options.LoginPath = "/login";
            options.LogoutPath = "/logout";
        });

builder.Services.AddControllersWithViews();

builder.Services.AddHttpContextAccessor();

builder.Services.AddData(builder.Configuration);
builder.Services.AddServices(builder.Configuration);
builder.Services.AddScoped<IPropertyService, PropertyService>();

builder.Services.AddAutoMapper(typeof(MappingProfile), typeof(DTOToViewModelMappingProfile));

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