using Ghando.Entity;

namespace Ghando.Service.RequestForms.Contracts.Dto;

public class GetRequestFormDto
{
    public Guid Id { get; set; }

    public string Name { get; set; } = default!;

    public string PhoneNumber { get; set; } = default!;

    public string Text { get; set; } = default!;

    public string Subject { get; set; } = default!;

    public RequestStatus Status { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }
}