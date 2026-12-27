using Ghando.Entity;
using Ghando.Service.Contracts;
using Ghando.Service.Identity;
using Ghando.Service.Identity.Contracts;
using Ghando.Service.Identity.Contracts.Dto;
using Ghando.Service.Identity.Contracts.Errors;
using Microsoft.AspNetCore.Identity;

namespace Infrastructure.identity;

public class AuthService : IAuthService
{
    private readonly UserManager<User>  _userManager;
    private readonly ITokenService  _tokenService;
    private readonly RoleManager<IdentityRole<Guid>> _roleManager;

    public AuthService(
        UserManager<User> userManager,
        ITokenService tokenService,
        RoleManager<IdentityRole<Guid>> roleManager)
    {
        _userManager = userManager;
        _tokenService = tokenService;
        _roleManager = roleManager;
    }

    public async Task<Result<string>> LoginAsync(
        LoginDto dto, 
        CancellationToken cancellationToken = default)
    {
        var user = await _userManager.FindByNameAsync(dto.UserName);

        if (user == null)
        {
            return AuthErrors.UserNotFound();
        }
        
        var isPasswordValid = await _userManager.CheckPasswordAsync(
            user, 
            dto.Password);

        if (!isPasswordValid)
        {
            return AuthErrors.WrongPassword();

        }
        
        var token = await _tokenService.GenerateTokenAsync(
            user,
            cancellationToken);

        return token;
    }
    
    public async Task<Result> SeedAdminAsync()
    {
        if (!await _roleManager.RoleExistsAsync("Admin"))
        {
            
            var roleResult = await _roleManager.CreateAsync(new IdentityRole<Guid>("Admin"));
            if (!roleResult.Succeeded)
                return Fail("Admin.RoleCreationFailed", roleResult);
        }

        var user = await _userManager.FindByNameAsync("Admin");
        if (user is null)
        {
            user = new User
            {
                UserName = "Admin",
                PhoneNumber = "09016847919"
            };

            var createResult = await _userManager.CreateAsync(user, "09177291540");
            if (!createResult.Succeeded)
                return Fail("Admin.UserCreationFailed", createResult);
        }

        if (!await _userManager.IsInRoleAsync(user, "Admin"))
        {
            var assignResult = await _userManager.AddToRoleAsync(user, "Admin");
            if (!assignResult.Succeeded)
                return Fail("Admin.RoleAssignmentFailed", assignResult);
        }

        return Result.Success();
    }

    private static Result Fail(string code, IdentityResult result) =>
        Result.Failure(new Error(
            code,
            ErrorType.Validation,
            string.Join("; ", result.Errors.Select(e => e.Description))));
}