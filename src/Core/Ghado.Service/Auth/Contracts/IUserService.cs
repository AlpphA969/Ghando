using Microsoft.AspNetCore.Identity;
using Ghando.Service.Contracts;
using Ghando.Service.Auth.Contracts.Dto;

namespace Ghando.Service.Auth.Contracts;

public interface IUserService
{
    Task<IdentityResult> Register(UserDto user);
    Task<Result<string>> Login(UserDto user);
}
