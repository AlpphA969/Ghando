namespace Ghando.Service.Categories.Contracts.Dto;

public class GetCategoryDto
{
    public string Title { get; set; } = default!;
    
    public Guid Id { get; set; }
    
}