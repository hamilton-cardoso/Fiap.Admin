using Fiap.Admin.Domain.Entities;

namespace Fiap.Admin.Infrastructure.Repositories;

public interface IMatriculaRepository
{
    Task<bool> ExistsAsync(Guid alunoId, Guid turmaId);
    Task CreateAsync(Matricula matricula);
    Task DeleteAsync(Guid alunoId, Guid turmaId);
    Task<(IEnumerable<Aluno> alunos, int total)> ListAlunosDaTurmaAsync(Guid turmaId, int page, int pageSize);
}