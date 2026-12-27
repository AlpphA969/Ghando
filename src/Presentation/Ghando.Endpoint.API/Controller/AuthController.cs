using Ghando.Service.Contracts;
using Ghando.Service.Identity.Contracts;
using Ghando.Service.Identity.Contracts.Dto;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Ghando.Endpoint.API.Controller;
[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly IAuthService  _authService;
    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<Result<string>> Login(
        [FromBody] LoginDto dto,
        CancellationToken cancellationToken = default)
    {
        var token = await _authService.LoginAsync(dto,cancellationToken);

        return token;

    }
    
}