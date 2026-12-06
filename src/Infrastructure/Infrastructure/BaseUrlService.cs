using Ghando.Service;
using Microsoft.AspNetCore.Http;

namespace Infrastructure;

public class BaseUrlService : IBaseUrlService
{
    private readonly IHttpContextAccessor   _accessor;

    public BaseUrlService(IHttpContextAccessor accessor)
    {
        _accessor = accessor;
    }

    public string BaseUrl => _accessor.HttpContext.Request.Scheme + "://" +
                             _accessor.HttpContext.Request.Host + "/uploads/";
}