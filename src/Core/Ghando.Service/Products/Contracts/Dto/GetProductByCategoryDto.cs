namespace Ghando.Service.Products.Contracts.Dto;

public class GetProductByCategoryDto
{
    public string Name { get; set; } = default!;
    
    public  string? Description { get; set; }
    
    public  string? ImageUrl { get; set; }

    public List<string> CategoryTitles { get; set; } = []; 



}