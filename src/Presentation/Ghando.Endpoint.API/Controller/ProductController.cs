using Ghando.Service.Contracts;
using Ghando.Service.Contracts.Dto;
using Ghando.Service.Products.Contracts;
using Ghando.Service.Products.Contracts.Dto;
using Microsoft.AspNetCore.Mvc;

namespace Ghando.Endpoint.API.Controller;
[ApiController]
[Route("api/products")]
public class ProductController : ControllerBase
{
    private readonly IProductService _productService;

    public ProductController(IProductService productService)
    {
        _productService = productService;
    }

    [HttpPost]
    public async Task<Result<Guid>> AddProductAsync(
        AddProductDto dto, 
        CancellationToken cancellationToken = default)
    {
        var  result = await _productService.CreateProduct(
            dto , 
            cancellationToken);
        
        return result;
    }

    [HttpGet]
    public async Task<Result<PagedListResult<GetProductsDto>>> GetProductsAsync(
        [FromQuery]  PaginationDto pagination,
        CancellationToken cancellationToken = default)
    {
        
        var result = await _productService.GetProducts(pagination, cancellationToken);

        return result;
    }
    
    [HttpGet("search")]
    public async Task<Result<PagedListResult<SearchProductDto>>> SearchProductAsync(
        [FromQuery] string search,
        [FromQuery] PaginationDto pagination,
        CancellationToken cancellationToken = default)
    {
        return await _productService.SearchProduct(
            search,
            pagination, 
            cancellationToken);
    }
    [HttpGet("{id:guid}")]
    public async Task<Result<PagedListResult<GetProductByCategoryDto>>> GetProductsByCategoryAsync(
        [FromRoute] Guid categoryId,
        [FromQuery] PaginationDto pagination,
        CancellationToken cancellationToken = default)
        => await _productService.GetProductsByCategory(categoryId, pagination, cancellationToken);
}