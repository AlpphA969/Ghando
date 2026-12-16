using Ghando.PersistenceEF.Extensions;
using Ghando.Service.Categories.Contracts;
using Ghando.Service.Categories.Contracts.Dto;
using Ghando.Service.Contracts;
using Ghando.Service.Contracts.Dto;
using Microsoft.EntityFrameworkCore;

namespace Ghando.PersistenceEF.Category;

public class CategoryRepository  : ICategoryRepository
{
    private  readonly DbSet<Entity.Category> _categories;
    
    public CategoryRepository(EFDataContext dbContext)
    {
        _categories = dbContext.Set<Entity.Category>();
    }

    public async Task<Guid> AddAsync(
        Entity.Category category,
        CancellationToken cancellationToken = default)
    {
        var result = await _categories.AddAsync(category,
            cancellationToken);
        
        return result.Entity.Id;
    }
 
    public async Task<int> CountByIdsAsync(
        List<Guid> ids,
        CancellationToken cancellationToken = default) {
        
        var result =  await _categories.CountAsync(c =>  
                ids.Contains(c.Id),
            cancellationToken);
        return result;
    }

    public async Task<bool> IsCategoryExistsByTitleAsync(
        string title,
        CancellationToken cancellationToken = default)
    {
        var result = await _categories
            .AnyAsync(c => c.Title == title , cancellationToken);
        
        return result;
    }

    public Task<PagedListResult<GetCategoryDto>> GetCategoriesAsync(
        PaginationDto pagination,
        CancellationToken cancellationToken = default)
    {
        var result =
            _categories
                .Select(c=> new GetCategoryDto
                {
                    Id = c.Id,
                    Title = c.Title,
                    ImageUrl = c.ImageUrl,
                })
                .ToPagedListAsync(pagination, cancellationToken);
        
        return result;
    }

    public async Task<List<GetCategoryDto>> GetAllCategoriesAsync(
        CancellationToken cancellationToken = default)
    {
        var result = await _categories
            .Select(c => new GetCategoryDto
            {
                Id = c.Id,
                Title = c.Title,
                ImageUrl = c.ImageUrl,
            })
            .ToListAsync(cancellationToken);

        return result;
    }
}