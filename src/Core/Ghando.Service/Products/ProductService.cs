using Ghando.Entity;
using Ghando.Service.Categories.Contracts;
using Ghando.Service.Contracts;
using Ghando.Service.Contracts.Dto;
using Ghando.Service.FileService.Contracts;
using Ghando.Service.FileService.Contracts.Exceptions;
using Ghando.Service.Products.Contracts;
using Ghando.Service.Products.Contracts.Dto;
using Ghando.Service.Products.Contracts.Exceptions;

namespace Ghando.Service.Products;

public class ProductService : IProductService
{
    private  readonly  IProductsRepository _repository;
    private readonly ICategoryRepository _categories;
    private readonly IBaseUrlService  _baseUrlService;
    private readonly IFileService _fileService;
    private  readonly  IUnitOfWork _unitOfWork;

    public ProductService(
        IProductsRepository repository, 
        IUnitOfWork unitOfWork ,  
        ICategoryRepository categories, 
        IFileService fileService,
        IBaseUrlService baseUrlService)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
        _categories =   categories;
        _fileService = fileService;
        _baseUrlService = baseUrlService;
    }
    
    
    
    public async Task<Result<Guid>> CreateProduct(
        AddProductDto dto, 
        CancellationToken cancellationToken = default)
    {

        if (dto.CategoryIds.Count == 0)
        {
            return ProductExceptions.CategoryRequired();
        }

        var isProductExsitsByName =
            await _repository.IsProductExistsByName(dto.Name,
                cancellationToken);
        if (isProductExsitsByName)
        {
            return ProductExceptions.ProductAlreadyExists;
        }
        
        var categoryIds =   dto.CategoryIds.Distinct().ToList();

        var categoriesCount = await _categories.CountByIdsAsync(
            categoryIds, 
            cancellationToken);
        
        if (categoriesCount != categoryIds.Count)
        {
            return ProductExceptions.CategoryNotFound;
            
        }

        var product = new Product
        {
            Name = dto.Name,

            Description = dto.Description,

            ProductCategories = categoryIds.Select(id => new ProductCategory
            {
                CategoryId = id
            }).ToList()

        };
        
        if (dto.File != null)
        {
            var uploadFileResult = await _fileService.UploadFile(dto.File);

            if (!uploadFileResult.IsSuccess)
            {
                
                return FileExceptions.FileUploadFailed();
            }
            
            product.ImageUrl = uploadFileResult.Value;


        }

        var id = await _repository.AddProduct(
            product, 
            cancellationToken);
        
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        
        return id;
    }

    public async Task<Result<PagedListResult<GetProductsDto>>> GetProducts(
        PaginationDto pagination,
        CancellationToken cancellationToken = default)
    {
        var products = await _repository.GetProducts(
            pagination, 
            cancellationToken);
        
        foreach (var p in products.Items)
        {
            if (p.ImageUrl != null)
            {
                p.ImageUrl = _baseUrlService.BaseUrl+ p.ImageUrl;
            }
        }

        return products;
    }

    public async Task<Result<PagedListResult<SearchProductDto>>> SearchProduct(
        string search, 
        PaginationDto pagination, 
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(search))
        {
            return ProductExceptions.SearchTermRequired;
        }
        var products = await _repository.SearchProduct(
            search.Trim(),
            pagination,
            cancellationToken);
        
        foreach (var p in products.Items)
        {
            if (p.ImageUrl != null)
            {
                p.ImageUrl = _baseUrlService.BaseUrl+ p.ImageUrl;;
                
            }
            
            
        }
        
        return products;
        
    }

    public async Task<Result<PagedListResult<GetProductByCategoryDto>>> GetProductsByCategory(
        Guid categoryId, 
        PaginationDto pagination, 
        CancellationToken cancellationToken = default)
    {
        var result = await _repository
            .GetProductsCategoriesAsync(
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