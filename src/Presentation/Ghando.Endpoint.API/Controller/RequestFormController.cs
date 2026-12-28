using Ghando.Service.Contracts;
using Ghando.Service.Contracts.Dto;
using Ghando.Service.RequestForms.Contracts;
using Ghando.Service.RequestForms.Contracts.Dto;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Ghando.Endpoint.API.Controller;
[ApiController]
[Route("api/RequestForms")]
public class RequestFormController :  ControllerBase
{
    private readonly IRequestFormService _service;
    
    public RequestFormController(IRequestFormService service)
    {
        _service = service;
    }

    [HttpPost]
    public async Task<Result<Guid>> AddRequestFormAsync(
        AddRequestFormDto dto,
        CancellationToken cancellationToken = default
    )
    {
        var result = await _service.AddRequestFormAsync(
            dto, 
            cancellationToken);
        return result;
    }

    [HttpGet]
    [Authorize(Roles = "Admin")]
    public async Task<Result<PagedListResult<GetRequestFormDto>>> GetRequestFormsAsync(
        [FromQuery] PaginationDto pagination,
        CancellationToken cancellationToken = default)
    {
        var result = await _service.GetRequestFormsAsync(
            pagination,
            cancellationToken);

        return result;
    }
    
}