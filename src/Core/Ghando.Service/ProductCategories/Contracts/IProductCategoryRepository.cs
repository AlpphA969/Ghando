using Ghando.Entity;
using Ghando.Service.Contracts;
using Ghando.Service.Contracts.Dto;
using Ghando.Service.ProductCategories.Contracts.Dto;

namespace Ghando.Service.ProductCategories.Contracts;

public interface IProductCategoryRepository
{
    Task<Guid>  AddProductCategoryAsync(ProductCategory prouctCategory , 
        CancellationToken cancellationToken = default);
    
    void DeleteProductCategory(ProductCategory prouctCategory);
    
    Task<List<ProductCategory>> GetProductCategoriesByProductIdAsync(Guid productId,
        PaginationDto pagination,
        CancellationToken cancellationToken = default);

    Task<PagedListResult<GetProductByCategoryDto>> GetProductCategoriesAsync(
        Guid categroyId , 
        PaginationDto pagination , 
        CancellationToken cancellationToken = default  
        );



}