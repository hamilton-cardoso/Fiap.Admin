using Fiap.Admin.Domain.Entities;

namespace Fiap.Admin.Infrastructure.Repositories;

public interface IAlunoRepository
{
    Task<bool> ExistsByCpfOrEmailAsync(string cpf, string email);
    Task<(IEnumerable<Aluno> alunos, int total)> ListAsync(string? q, int page, int pageSize);
    Task<Aluno?> GetAsync(Guid id);
    Task CreateAsync(Aluno aluno);
    Task UpdateAsync(Aluno aluno);
    Task DeleteAsync(Guid id);
}