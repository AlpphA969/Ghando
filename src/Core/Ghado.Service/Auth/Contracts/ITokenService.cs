using Ghando.Entity;

namespace Ghando.Service.Auth.Contracts;

public interface ITokenService
{
    Task<string> GenerateTokenAsync(User user);
}
