using Ghando.Service.Contracts;

namespace Ghando.Service.Auth.Contracts.Exception;

public static class UserExceptions
{
    public static Result<string> UserNotFound() =>
        Result<string>.Failure("User not found.");

    public static Result<string> WrongPassword() =>
        Result<string>.Failure("Wrong password.");
}
