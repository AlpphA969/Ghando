namespace Ghando.Entity;

public class Category : Abstract.Entity
{
    public string Title { set; get; } = default!;
    
    public string? ImageUrl { set; get; }

    public List<ProductCategory> ProductCategories { set; get; } = [];

}