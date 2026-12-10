using Ghando.Service.Contracts;
using Ghando.Service.Contracts.Dto;
using Ghando.Service.ProductCategories.Contracts;
using Ghando.Service.ProductCategories.Contracts.Dto;
using Microsoft.AspNetCore.Mvc;

namespace Ghando.Endpoint.API.Controller;

[ApiController]
[Route("api/product-categories")]
public class ProductCategoryController : ControllerBase
{
    private readonly IProductCategoriesService _service;

    public ProductCategoryController(IProductCategoriesService service)
        => _service = service;

    [HttpGet]
    public async Task<Result<PagedListResult<GetProductByCategoryDto>>> GetProductsByCategoryAsync(
        Guid categoryId,
        [FromQuery] PaginationDto pagination,
        CancellationToken cancellationToken = default)
        => await _service.GetProductsByCategory(categoryId, pagination, cancellationToken);
}