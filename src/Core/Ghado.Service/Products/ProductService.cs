using Ghando.Entity;
using Ghando.PersistenceEF;
using Ghando.Service.Contracts;
using Ghando.Service.Contracts.Dto;
using Ghando.Service.Products.Contracts;
using Ghando.Service.Products.Contracts.Dto;
using Microsoft.EntityFrameworkCore;

namespace Ghando.Service.Products;

public class ProductService : IProductService
{
    private readonly EFDataContext _context;

    public ProductService(EFDataContext context)
    {
        _context = context;
    }

    public Task<Result<Guid>> CreateProduct(AddProductDto dto, CancellationToken cancellationToken = default)
    {
        var product = new Product
        {
            Id = Guid.NewGuid(),
            Name = dto.Name,
            Description = dto.Description,
            Price = dto.Price
        };

        _context.Products.Add(product);
        return Task.FromResult(Result<Guid>.Success(product.Id));
    }

    public Task<Result<PagedListResult<GetProductsDto>>> GetProducts(PaginationDto pagination, CancellationToken cancellationToken = default)
    {
        var query = _context.Products.AsQueryable();
        var total = query.Count();
        var items = query
            .Skip((pagination.Page - 1) * pagination.PageSize)
            .Take(pagination.PageSize)
            .Select(p => new GetProductsDto
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                Price = p.Price
            })
            .ToList();

        return Task.FromResult(Result<PagedListResult<GetProductsDto>>.Success(new PagedListResult<GetProductsDto>
        {
            Items = items,
            TotalCount = total,
            Page = pagination.Page,
            PageSize = pagination.PageSize
        }));
    }

    public Task<Result<PagedListResult<SearchProductDto>>> SearchProduct(string search, PaginationDto pagination, CancellationToken cancellationToken = default)
    {
        var query = _context.Products.Where(p => p.Name.Contains(search)).AsQueryable();
        var total = query.Count();
        var items = query
            .Skip((pagination.Page - 1) * pagination.PageSize)
            .Take(pagination.PageSize)
            .Select(p => new SearchProductDto
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                Price = p.Price
            })
            .ToList();

        return Task.FromResult(Result<PagedListResult<SearchProductDto>>.Success(new PagedListResult<SearchProductDto>
        {
            Items = items,
            TotalCount = total,
            Page = pagination.Page,
            PageSize = pagination.PageSize
        }));
    }
}
