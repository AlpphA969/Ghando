using System.ComponentModel.DataAnnotations;

namespace Ghando.Service.RequestForms.Contracts.Dto;

public class AddRequestFormDto
{
    [Required, StringLength(100)] public string Name { get; set; } = default!;

    [Required, StringLength(4000)] public string Text { get; set; } = default!;

    [Required, StringLength(200)]
    public string Subject { get; set; } = default!;

    [Required, StringLength(11)]
    public string PhoneNumber { get; set; } = default!;
}