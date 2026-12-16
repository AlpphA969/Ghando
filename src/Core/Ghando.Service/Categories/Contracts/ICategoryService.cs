using Ghando.Service.Categories.Contracts.Dto;
using Ghando.Service.Contracts;
using Ghando.Service.Contracts.Dto;

namespace Ghando.Service.Categories.Contracts;

public interface ICategoryService
{
    Task<Result<Guid>>  AddAsync(
        AddCategoryDto dto,
        CancellationToken cancellationToken = default);

    Task<Result<PagedListResult<GetCategoryDto>>> GetCategoriesAsync(
        PaginationDto  pagination,
        CancellationToken cancellationToken = default);

    Task<Result<List<GetCategoryDto>>> GetAllCategoriesAsync(
        CancellationToken cancellationToken = default);
}