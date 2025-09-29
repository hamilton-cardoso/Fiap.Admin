using Fiap.Admin.Application;

namespace Fiap.Admin.Application.Services;

public interface IMatriculaService
{
    Task CreateAsync(MatriculaCreateDto dto);
    Task DeleteAsync(Guid alunoId, Guid turmaId);
    Task<PagedResult<AlunoListItemDto>> ListAlunosDaTurmaAsync(Guid turmaId, int page, int pageSize);
}