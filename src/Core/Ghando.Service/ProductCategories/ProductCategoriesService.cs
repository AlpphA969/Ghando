using Ghando.Service.Contracts;
using Ghando.Service.Contracts.Dto;
using Ghando.Service.ProductCategories.Contracts;
using Ghando.Service.ProductCategories.Contracts.Dto;

namespace Ghando.Service.ProductCategories;

public class ProductCategoriesService : IProductCategoriesService
{

    private readonly IProductCategoryRepository _repository;
    private readonly IBaseUrlService _baseUrlService;

    public ProductCategoriesService(
        IProductCategoryRepository repository,  IBaseUrlService baseUrlService1)
    {
        _repository = repository;
        _baseUrlService = baseUrlService1;
    }
    public  async Task<Result<PagedListResult<GetProductByCategoryDto>>> GetProductsByCategory(
        Guid categoryId,
        PaginationDto pagination, 
        CancellationToken cancellationToken = default)
    {
        var result = await _repository
            .GetProductCategoriesAsync(
                categoryId,
                pagination, 
                cancellationToken);
        
        foreach (var p in result.Items)
        {
            if (p.ImageUrl != null)
                p.ImageUrl = _baseUrlService.BaseUrl+ p.ImageUrl;;
        }

        return result;
    }
}