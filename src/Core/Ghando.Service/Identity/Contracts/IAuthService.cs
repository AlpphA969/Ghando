using Ghando.Service.Contracts;
using Ghando.Service.Identity.Contracts.Dto;

namespace Ghando.Service.Identity.Contracts;

public interface IAuthService
{
    Task<Result<string>> LoginAsync(LoginDto dto,
        CancellationToken cancellationToken = default);

    Task<Result> SeedAdminAsync();
}