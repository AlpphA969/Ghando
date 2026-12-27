using Ghando.Service.Contracts;

namespace Ghando.Service.Identity.Contracts.Errors;

public static class AuthErrors
{
    public static Error UserNotFound()
    {
        return new("UserNotFound" , ErrorType.NotFound , "user not found");
    }

    public static Error WrongPassword()
    {
        return new("WrongPassword",ErrorType.InvalidInput, "wrong password");
    }
    
}