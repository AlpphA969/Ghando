using System.ComponentModel.DataAnnotations;
using Microsoft.AspNet.Http;
using IFormFile = Microsoft.AspNetCore.Http.IFormFile;

namespace Ghando.Service.Categories.Contracts.Dto;

public class AddCategoryDto
{
    [Required] 
    public string Title { get; set; } = default!;
    
    public IFormFile? File { get; set; }
    
}