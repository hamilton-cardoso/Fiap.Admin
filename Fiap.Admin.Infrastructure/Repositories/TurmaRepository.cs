using Microsoft.EntityFrameworkCore;
using Fiap.Admin.Domain.Entities;
using Fiap.Admin.Infrastructure.Persistence;

namespace Fiap.Admin.Infrastructure.Repositories;

public class TurmaRepository : ITurmaRepository
{
    private readonly FiapAdminDbContext _context;

    public TurmaRepository(FiapAdminDbContext context)
    {
        _context = context;
    }

    public async Task<(IEnumerable<TurmaWithCount> turmas, int total)> ListAsync(int page, int pageSize)
    {
        var query = _context.Turmas
            .AsNoTracking()
            .Select(t => new TurmaWithCount
            {
                Turma = t,
                AlunosCount = t.Matriculas.Count(m => m.Status == 1)
            });

        var total = await query.CountAsync();

        var turmas = await query
            .OrderBy(t => t.Turma.Nome)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return (turmas, total);
    }

    public async Task<Turma?> GetAsync(Guid id)
    {
        return await _context.Turmas
            .AsNoTracking()
            .FirstOrDefaultAsync(t => t.Id == id);
    }

    public async Task CreateAsync(Turma turma)
    {
        _context.Turmas.Add(turma);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Turma turma)
    {
        _context.Turmas.Update(turma);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Guid id)
    {
        await _context.Turmas
            .Where(t => t.Id == id)
            .ExecuteDeleteAsync();
    }
}