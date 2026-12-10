using Ghando.Service.Contracts;
using Ghando.Service.Contracts.Dto;
using Ghando.Service.ProductCategories.Contracts.Dto;

namespace Ghando.Service.ProductCategories.Contracts;

public interface IProductCategoriesService
{
    Task<Result<PagedListResult<GetProductByCategoryDto>>> GetProductsByCategory(
        Guid categoryId,
        PaginationDto pagination, 
        CancellationToken cancellationToken = default);
    
}