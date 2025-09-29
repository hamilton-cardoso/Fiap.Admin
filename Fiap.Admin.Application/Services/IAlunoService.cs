using Fiap.Admin.Application;

namespace Fiap.Admin.Application.Services;

public interface IAlunoService
{
    Task<PagedResult<AlunoListItemDto>> ListAsync(string? q, int page, int pageSize);
    Task<AlunoListItemDto> CreateAsync(AlunoCreateDto dto);
    Task<AlunoListItemDto> GetAsync(Guid id);
    Task<AlunoListItemDto> UpdateAsync(Guid id, AlunoUpdateDto dto);
    Task DeleteAsync(Guid id);
}