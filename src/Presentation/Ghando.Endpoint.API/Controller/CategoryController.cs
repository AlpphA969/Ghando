using Ghando.Service.Categories.Contracts;
using Ghando.Service.Categories.Contracts.Dto;
using Ghando.Service.Contracts;
using Ghando.Service.Contracts.Dto;
using Ghando.Service.Products.Contracts;
using Ghando.Service.Products.Contracts.Dto;
using Microsoft.AspNetCore.Mvc;

namespace Ghando.Endpoint.API.Controller;

[ApiController]
[Route("api/categories")]
public class CategoryController : ControllerBase
{
    private readonly ICategoryService _service;
    private readonly IProductService _productService;

    public CategoryController(ICategoryService service, IProductService productService)
    {
        _service = service;
        _productService = productService;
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

    [HttpGet("{categoryId:guid}/products")]
    public async Task<Result<PagedListResult<GetProductByCategoryDto>>> GetProductsByCategoryAsync(
        [FromRoute] Guid categoryId,
        [FromQuery] PaginationDto pagination,
        CancellationToken cancellationToken = default)
    {
        var products = await _productService.GetProductsByCategory(
            categoryId,
            pagination,
            cancellationToken);

        return products;
    }
}