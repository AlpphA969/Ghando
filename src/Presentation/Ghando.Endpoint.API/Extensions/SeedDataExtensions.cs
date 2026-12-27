using Ghando.Service.Identity.Contracts;
using Infrastructure.identity;

namespace Ghando.Endpoint.API.Extensions;

public static class SeedDataExtensions
{
    
    public static async Task AddSeedData(this WebApplication app)
    {
        using var scope = app.Services.CreateScope();
        
        var authService = scope.ServiceProvider
            .GetRequiredService<IAuthService>();
            
        await authService.SeedAdminAsync();
    }
    
}