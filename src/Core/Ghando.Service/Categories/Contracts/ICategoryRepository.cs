using Ghando.Entity;
using Ghando.Service.Categories.Contracts.Dto;
using Ghando.Service.Contracts;
using Ghando.Service.Contracts.Dto;

namespace Ghando.Service.Categories.Contracts;

public interface ICategoryRepository
{

    Task<Guid> AddAsync(Category category,
        CancellationToken cancellationToken = default);
    
    Task<int> CountByIdsAsync(
        List<Guid> ids, 
        CancellationToken cancellationToken = default);

    Task<bool> IsCategoryExistsByTitleAsync(
        string title,
        CancellationToken cancellationToken = default);

    Task<PagedListResult<GetCategoryDto>> GetCategoriesAsync(
        PaginationDto paginationDto,
        CancellationToken cancellationToken = default);

    Task<List<GetCategoryDto>> GetAllCategoriesAsync(
        CancellationToken cancellationToken = default);


}