using Ghando.Entity;
using Ghando.PersistenceEF.Extensions;
using Ghando.Service.Contracts;
using Ghando.Service.Contracts.Dto;
using Ghando.Service.ProductCategories.Contracts;
using Ghando.Service.ProductCategories.Contracts.Dto;
using Microsoft.EntityFrameworkCore;

namespace Ghando.PersistenceEF.Category;

public class ProductCategoryRepository : IProductCategoryRepository
{
    private readonly DbSet<ProductCategory> _productCategories; 
    
    public ProductCategoryRepository(EFDataContext context)
    {
        _productCategories = context.Set<ProductCategory>();
    }
    
    public async Task<Guid> AddProductCategoryAsync(ProductCategory prouctCategory, 
        CancellationToken cancellationToken = default)
    {
        var result  = await _productCategories.
            AddAsync(prouctCategory, cancellationToken);

        return result.Entity.Id; 
    }

    public void DeleteProductCategory(ProductCategory prouctCategory)
    {
        _productCategories.Remove(prouctCategory);
    }

    public async Task<List<ProductCategory>> GetProductCategoriesByProductIdAsync(Guid productId,
        PaginationDto pagination,
        CancellationToken cancellationToken = default)
    {
      List<ProductCategory>  result = await _productCategories
          .Where(p => p.ProductId == productId)
          .ToListAsync(cancellationToken);

      return result;
    }

    public async Task<PagedListResult<GetProductByCategoryDto>> GetProductCategoriesAsync(
        Guid categroyId, 
        PaginationDto pagination,
        CancellationToken cancellationToken = default)
    {
        var result = await _productCategories.Where(product =>
            product.CategoryId.Equals(categroyId))
            .OrderBy(product => product.CategoryId)
            .Select(p => new GetProductByCategoryDto
            {
                Name = p.Product.Name,
                Description = p.Product.Description,
                ImageUrl = p.Product.ImageUrl,
                Categories = p.Product.ProductCategories.Select(p=> p.CategoryId).ToList()
            })
            .ToPagedListAsync(pagination, cancellationToken);

        return result;
    }
}