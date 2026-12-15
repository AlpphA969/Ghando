using Ghando.Service.Categories.Contracts;
using Ghando.Service.Categories.Contracts.Dto;
using Ghando.Service.Contracts;
using Ghando.Service.Contracts.Dto;
using Microsoft.AspNetCore.Mvc;

namespace Ghando.Endpoint.API.Controller;

[ApiController]
[Route("api/categories")]
public class CategoryController : ControllerBase
{
    private readonly ICategoryService _service;

    public CategoryController(ICategoryService service)
    {
        _service = service;
    }

    [HttpPost]
    public async Task<Result<Guid>> AddAsync(
        [FromForm] AddCategoryDto dto,
        CancellationToken cancellationToken)
    {
        var result = await _service.AddAsync(dto, cancellationToken);
        return result;
    }

    [HttpGet]
    public async Task<Result<PagedListResult<GetCategoryDto>>>
        GetCategoriesAsync(
            [FromQuery] PaginationDto pagination,
            CancellationToken cancellationToken = default)
    {
        var result = await _service.GetCategoriesAsync(pagination, cancellationToken);
        
        return result;
    }
}