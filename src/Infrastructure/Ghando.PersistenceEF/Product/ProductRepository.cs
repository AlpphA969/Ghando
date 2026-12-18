using Ghando.Entity;
using Ghando.PersistenceEF.Extensions;
using Ghando.Service.Contracts;
using Ghando.Service.Contracts.Dto;
using Ghando.Service.Products.Contracts;
using Ghando.Service.Products.Contracts.Dto;
using Microsoft.EntityFrameworkCore;

namespace Ghando.PersistenceEF.Product;

public class ProductRepository : IProductsRepository
{
    private readonly DbSet<Entity.Product> _products;
    private readonly DbSet<Entity.ProductCategory> _productCategory;

    public ProductRepository(EFDataContext context)
    {
        _productCategory = context.Set<ProductCategory>();

        _products = context.Set<Entity.Product>();
    }

    public async Task<Guid> AddProduct(Entity.Product product,
        CancellationToken cancellationToken = default)
    {
        var result = await _products.AddAsync(product,
            cancellationToken);

        return result.Entity.Id;
    }

    public async Task<PagedListResult<GetProductsDto>> GetProducts(
        PaginationDto pagination,
        CancellationToken cancellationToken = default)
    {
        return await _products.Select(p => new GetProductsDto
            {
                Id = p.Id,

                Name = p.Name,

                ImageUrl = p.ImageUrl,

                Description = p.Description,

                CreatedAt = p.CreatedAt,

                UpdatedAt = p.UpdatedAt,

                Categories = p.ProductCategories
                    .Select(pc => pc.Category.Title).ToList()
            })
            .ToPagedListAsync(pagination, cancellationToken);
    }

    public async Task<PagedListResult<SearchProductDto>> SearchProduct(
        string search,
        PaginationDto pagination,
        CancellationToken cancellationToken = default)
    {
        var products = await _products
            .Where(p => p.Description != null && 
                        (p.Name.Contains(search) || 
                         p.Description.Contains(search)))
            .OrderBy(p => p.Id)
            .Select(p => new SearchProductDto
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                ImageUrl = p.ImageUrl,
                CategoryTitles = p.ProductCategories.Select(pc=> pc.Category.Title).ToList()
            })
            .ToPagedListAsync(pagination, cancellationToken);
        
        return products;
    }

    public async Task<bool> IsProductExistsByName(string name,
        CancellationToken cancellationToken = default)
    {
        var result =
            await _products.AnyAsync(p => p.Name == name, cancellationToken);
        return result;
    }

    public  async Task<PagedListResult<GetProductByCategoryDto>> GetProductsCategoriesAsync(
        Guid categroyId,
        PaginationDto pagination,
        CancellationToken cancellationToken = default)
    {
        var result = await _productCategory.Where(product =>
                product.CategoryId == categroyId)
            .OrderBy(product => product.CategoryId)
            .Select(p => new GetProductByCategoryDto
            {
                Name = p.Product.Name,
                Description = p.Product.Description,
                ImageUrl = p.Product.ImageUrl,
                CategoryTitles= p.Product.ProductCategories.Select(p=> p.Category.Title).ToList()
            })
            .ToPagedListAsync(pagination, cancellationToken);

        return result;
    }
}