using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Ghando.Service.Auth.Contracts;
using Ghando.Service.Auth.Contracts.Dto;
using Ghando.Service.Contracts;

namespace Ghando.Endpoint.API.Controller;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly IUserService _userService;

    public AuthController(IUserService userService)
    {
        _userService = userService;
    }

    [HttpPost("register")]
    [AllowAnonymous]
    public async Task<IdentityResult> Register([FromBody] UserDto user)
    {
        var result = await _userService.Register(user);
        return result;
    }

    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<Result<string>> Login([FromBody] UserDto user)
    {
        var result = await _userService.Login(user);
        return result;
    }

    [HttpGet("me")]
    public IActionResult Me() =>
        Ok(User.Claims.Select(c => new { c.Type, c.Value }));
}
