using Ghando.Entity;
using Ghando.Service.Categories.Contracts;
using Ghando.Service.Categories.Contracts.Dto;
using Ghando.Service.Categories.Contracts.Exceptions;
using Ghando.Service.Contracts;
using Ghando.Service.Contracts.Dto;

namespace Ghando.Service.Categories;

public class CategoryService : ICategoryService
{
    private readonly ICategoryRepository _repository;
    private readonly IUnitOfWork _unitOfWork;

    public CategoryService(ICategoryRepository repository,
        IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<Guid>> AddAsync(AddCategoryDto dto,
        CancellationToken cancellationToken = default)
    {
        var isCategoryExistsByName =
            await _repository.IsCategoryExistsByTitleAsync(
                dto.Title,
                cancellationToken);
        
        if (isCategoryExistsByName)
        {
            return CategoryExceptions.CategoryAlreadyExists;
        }

        var category = new Category
        {
            Title = dto.Title
        };

        var result = await _repository.AddAsync(category, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return result;
    }

    public async Task<Result<PagedListResult<GetCategoryDto>>> GetCategoriesAsync(
        PaginationDto pagination, CancellationToken cancellationToken)
    {

        var result =
            await _repository.GetCategoriesAsync(pagination, cancellationToken);
        return result;
    }
}