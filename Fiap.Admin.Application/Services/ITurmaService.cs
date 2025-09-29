using Fiap.Admin.Application;

namespace Fiap.Admin.Application.Services;

public interface ITurmaService
{
    Task<PagedResult<TurmaListItemDto>> ListAsync(int page, int pageSize);
    Task<TurmaListItemDto> CreateAsync(TurmaCreateDto dto);
    Task<TurmaListItemDto> GetAsync(Guid id);
    Task<TurmaListItemDto> UpdateAsync(Guid id, TurmaUpdateDto dto);
    Task DeleteAsync(Guid id);
}