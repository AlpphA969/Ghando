namespace Ghando.Service.Products.Contracts.Dto;

public class SearchProductDto
{
    public Guid Id { get; set; }
    
    public string Name { get; set; } = default!;
    
    public string? Description { get; set; }
    
    public string? ImageUrl { get; set; }
    
    
}