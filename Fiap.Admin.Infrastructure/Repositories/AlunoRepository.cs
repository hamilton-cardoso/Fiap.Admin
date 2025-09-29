using Microsoft.EntityFrameworkCore;
using Fiap.Admin.Domain.Entities;
using Fiap.Admin.Infrastructure.Persistence;

namespace Fiap.Admin.Infrastructure.Repositories;

public class AlunoRepository : IAlunoRepository
{
    private readonly FiapAdminDbContext _context;

    public AlunoRepository(FiapAdminDbContext context)
    {
        _context = context;
    }

    public async Task<bool> ExistsByCpfOrEmailAsync(string cpf, string email)
    {
        return await _context.Alunos
            .AsNoTracking()
            .AnyAsync(a => a.Cpf == cpf || a.Email == email);
    }

    public async Task<(IEnumerable<Aluno> alunos, int total)> ListAsync(string? q, int page, int pageSize)
    {
        var query = _context.Alunos.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(q))
            query = query.Where(a => a.Nome.Contains(q));

        var total = await query.CountAsync();
        
        var alunos = await query
            .OrderBy(a => a.Nome)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return (alunos, total);
    }

    public async Task<Aluno?> GetAsync(Guid id)
    {
        return await _context.Alunos
            .AsNoTracking()
            .FirstOrDefaultAsync(a => a.Id == id);
    }

    public async Task CreateAsync(Aluno aluno)
    {
        _context.Alunos.Add(aluno);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Aluno aluno)
    {
        _context.Alunos.Update(aluno);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Guid id)
    {
        await _context.Alunos
            .Where(a => a.Id == id)
            .ExecuteDeleteAsync();
    }
}