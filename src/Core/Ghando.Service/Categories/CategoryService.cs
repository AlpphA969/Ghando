using Ghando.Entity;
using Ghando.Service.Categories.Contracts;
using Ghando.Service.Categories.Contracts.Dto;
using Ghando.Service.Categories.Contracts.Exceptions;
using Ghando.Service.Contracts;
using Ghando.Service.Contracts.Dto;
using Ghando.Service;

namespace Ghando.Service.Categories;

public class CategoryService : ICategoryService
{
    private readonly ICategoryRepository _repository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IBaseUrlService _baseUrlService;

    public CategoryService(ICategoryRepository repository,
        IUnitOfWork unitOfWork,
        IBaseUrlService baseUrlService)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
        _baseUrlService = baseUrlService;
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
            Title = dto.Title,
            ImageUrl = dto.ImageUrl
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

        foreach (var c in result.Items)
        {
            if (c.ImageUrl != null)
            {
                c.ImageUrl = _baseUrlService.BaseUrl + c.ImageUrl;
            }
        }

        return result;
    }
}