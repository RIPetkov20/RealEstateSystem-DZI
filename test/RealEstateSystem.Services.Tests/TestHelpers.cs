/*using Microsoft.EntityFrameworkCore;
using RealEstateSystem.Data;

namespace RealEstateSystem.Services.Tests;

public static class TestHelpers
{
    public static RealEstateDbContext CreateDbContext()
    {
        var dbContextOptions = new DbContextOptionsBuilder<RealEstateDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString());
        
        return new RealEstateDbContext(dbContextOptions.Options);
    }
}*/