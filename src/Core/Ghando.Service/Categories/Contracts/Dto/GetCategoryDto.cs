namespace Ghando.Service.Categories.Contracts.Dto;

public class GetCategoryDto
{
    public string Title { get; set; } = default!;
    
    public string? ImageUrl { get; set; }

    public Guid Id { get; set; }
    
}