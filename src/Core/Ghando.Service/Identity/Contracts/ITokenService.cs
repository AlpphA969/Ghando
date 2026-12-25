using Ghando.Entity;
using Microsoft.AspNetCore.Identity;
namespace Ghando.Service.Identity.Contracts;

public interface ITokenService
{
    Task<string> GenerateTokenAsync(
        User user,
        CancellationToken cancellationToken = default);

}