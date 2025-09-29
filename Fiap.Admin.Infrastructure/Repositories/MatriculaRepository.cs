using Microsoft.EntityFrameworkCore;
using Fiap.Admin.Domain.Entities;
using Fiap.Admin.Infrastructure.Persistence;

namespace Fiap.Admin.Infrastructure.Repositories;

public class MatriculaRepository : IMatriculaRepository
{
    private readonly FiapAdminDbContext _context;

    public MatriculaRepository(FiapAdminDbContext context)
    {
        _context = context;
    }

    public async Task<bool> ExistsAsync(Guid alunoId, Guid turmaId)
    {
        return await _context.Matriculas
            .AsNoTracking()
            .AnyAsync(m => m.AlunoId == alunoId && m.TurmaId == turmaId && m.Status == 1);
    }

    public async Task CreateAsync(Matricula matricula)
    {
        _context.Matriculas.Add(matricula);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Guid alunoId, Guid turmaId)
    {
        await _context.Matriculas
            .Where(m => m.AlunoId == alunoId && m.TurmaId == turmaId)
            .ExecuteUpdateAsync(m => m.SetProperty(x => x.Status, (byte)0));
    }

    public async Task<(IEnumerable<Aluno> alunos, int total)> ListAlunosDaTurmaAsync(Guid turmaId, int page, int pageSize)
    {
        var query = _context.Matriculas
            .AsNoTracking()
            .Where(m => m.TurmaId == turmaId && m.Status == 1)
            .Select(m => m.Aluno);

        var total = await query.CountAsync();

        var alunos = await query
            .OrderBy(a => a.Nome)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return (alunos, total);
    }
}