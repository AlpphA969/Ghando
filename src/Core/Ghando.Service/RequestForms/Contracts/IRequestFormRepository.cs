using Ghando.Entity;
using Ghando.Service.Contracts;
using Ghando.Service.Contracts.Dto;
using Ghando.Service.RequestForms.Contracts.Dto;

namespace Ghando.Service.RequestForms.Contracts;

public interface IRequestFormRepository
{
    Task<Guid> AddRequestFormAsync(
        RequestForm requestForm , 
        CancellationToken  cancellationToken =  default);

    Task<PagedListResult<GetRequestFormDto>> GetRequestFormsAsync(
        PaginationDto pagination,
        CancellationToken cancellationToken = default);
}