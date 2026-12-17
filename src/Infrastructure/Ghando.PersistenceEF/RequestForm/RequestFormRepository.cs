using Ghando.PersistenceEF.Extensions;
using Ghando.Service.RequestForms.Contracts;
using Ghando.Service.RequestForms.Contracts.Dto;
using Ghando.Service.Contracts;
using Ghando.Service.Contracts.Dto;
using Microsoft.EntityFrameworkCore;

namespace Ghando.PersistenceEF.RequestForm;

public class RequestFormRepository : IRequestFormRepository

{
    private readonly DbSet<Entity.RequestForm> _requestForms;

    public RequestFormRepository(EFDataContext context)
    {
        _requestForms = context.Set<Entity.RequestForm>();
    }


    public async Task<Guid> AddRequestFormAsync(
        Entity.RequestForm requestForm, 
        CancellationToken cancellationToken = default)
    {
        var result =await _requestForms.AddAsync(requestForm,
            cancellationToken);

return result.Entity.Id ;
        
    }

    public async Task<PagedListResult<GetRequestFormDto>> GetRequestFormsAsync(
        PaginationDto pagination,
        CancellationToken cancellationToken = default)
    {
        var requests = await  _requestForms
            .OrderByDescending(r => r.CreatedAt)
            .ThenByDescending(r => r.Id)
            .Select(r => new GetRequestFormDto
            {
                Id = r.Id,
                Name = r.Name,
                PhoneNumber = r.PhoneNumber,
                Text = r.Text,
                Subject = r.Subject,
                Status = r.Status,
                CreatedAt = r.CreatedAt,
                UpdatedAt = r.UpdatedAt,
            })
            .ToPagedListAsync(pagination, cancellationToken);

        return requests;
    }
}