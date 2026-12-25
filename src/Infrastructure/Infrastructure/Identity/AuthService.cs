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

    public AuthService(
        UserManager<User> userManager,
        ITokenService tokenService)
    {
        _userManager = userManager;
        _tokenService = tokenService;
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
        
        var passwordValid = await _userManager.CheckPasswordAsync(user, dto.Password);

        if (!passwordValid)
        {
            return AuthErrors.WrongPassword();

        }
        
        var token = await _tokenService.GenerateTokenAsync(user,cancellationToken);

        return token;



    }
}