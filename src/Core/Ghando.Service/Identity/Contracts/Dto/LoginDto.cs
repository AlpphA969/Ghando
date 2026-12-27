using System.ComponentModel.DataAnnotations;

namespace Ghando.Service.Identity.Contracts.Dto;

public class LoginDto
{
    [Required] 
    public string UserName { get; set; } = default!;

    [Required]
    public string Password { get; set; } = default!;
}