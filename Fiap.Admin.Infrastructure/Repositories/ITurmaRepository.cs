using Fiap.Admin.Domain.Entities;

namespace Fiap.Admin.Infrastructure.Repositories;

public class TurmaWithCount
{
    public Turma Turma { get; set; } = null!;
    public int AlunosCount { get; set; }
}

public interface ITurmaRepository
{
    Task<(IEnumerable<TurmaWithCount> turmas, int total)> ListAsync(int page, int pageSize);
    Task<Turma?> GetAsync(Guid id);
    Task CreateAsync(Turma turma);
    Task UpdateAsync(Turma turma);
    Task DeleteAsync(Guid id);
}