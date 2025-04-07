using System;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;
using RealEstateSystem.Data;

namespace RealEstateSystem.Presentation.Tests;

public class CustomWebApplicationFactory : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Test");
        
        builder.ConfigureAppConfiguration((context, configBuilder) =>
        {
            configBuilder.AddJsonFile("appsettings.Test.json", optional: false);
        });
        
        builder.ConfigureServices(services =>
        {
            // Set up test database with a unique name for parallel test execution
            var serviceProvider = new ServiceCollection()
                .AddEntityFrameworkSqlServer()
                .BuildServiceProvider();
            
            services.AddDbContext<RealEstateDbContext>(options =>
            {
                options.UseSqlServer($"Server=(localdb)\\MSSQLLocalDB;Database=RealEstateSystemDB_Test_{Guid.NewGuid()};Trusted_Connection=True;TrustServerCertificate=true;");
                options.UseInternalServiceProvider(serviceProvider);
            });

            // Replace IHttpContextAccessor with a fake one that provides a user ID
            services.AddSingleton<IHttpContextAccessor>(new FakeHttpContextAccessor());

            // Build service provider to ensure our services have been registered
            var sp = services.BuildServiceProvider();

            // Create scope to get our db context
            using var scope = sp.CreateScope();
            var scopedServices = scope.ServiceProvider;
            var db = scopedServices.GetRequiredService<RealEstateDbContext>();

            // Ensure database is created and initial seed data is applied
            db.Database.EnsureCreated();
            
            // Add test seed data
            TestDataSeeder.SeedTestData(db);
        });
        
        base.ConfigureWebHost(builder);
    }
}