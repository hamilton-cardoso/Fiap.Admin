using Microsoft.EntityFrameworkCore;
using Fiap.Admin.Domain.Entities;
using Fiap.Admin.Infrastructure.Persistence;

namespace Fiap.Admin.Infrastructure.Repositories;

public class AdminUserRepository : IAdminUserRepository
{
    private readonly FiapAdminDbContext _context;

    public AdminUserRepository(FiapAdminDbContext context)
    {
        _context = context;
    }

    public async Task<AdminUser?> GetByEmailAsync(string email)
    {
        return await _context.AdminUsers
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Email == email);
    }
}