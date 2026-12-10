namespace Ghando.Service.ProductCategories.Contracts.Dto;

public class GetProductByCategoryDto
{
    public string Name { get; set; } = default!;
    
    public  string? Description { get; set; }
    
    public  string? ImageUrl { get; set; }
    
    public  List<Guid>? Categories { get; set; }
    
    
    
}