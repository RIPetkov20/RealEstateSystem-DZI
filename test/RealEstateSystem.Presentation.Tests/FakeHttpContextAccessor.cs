using System.Security.Claims;
using Microsoft.AspNetCore.Http;

namespace RealEstateSystem.Presentation.Tests;

public class FakeHttpContextAccessor : IHttpContextAccessor
{
    public FakeHttpContextAccessor()
    {
        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, "7C01B312-4CF9-4DA1-A078-1666ABD45932"),
            new Claim(ClaimTypes.Name, "test@example.com")
        };
        
        var identity = new ClaimsIdentity(claims, "Test");
        var principal = new ClaimsPrincipal(identity);
        
        HttpContext = new DefaultHttpContext
        {
            User = principal
        };
    }
    
    public HttpContext HttpContext { get; set; }
}