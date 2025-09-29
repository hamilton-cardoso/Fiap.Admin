using Fiap.Admin.Domain.Entities;

namespace Fiap.Admin.Infrastructure.Repositories;

public interface IAdminUserRepository
{
    Task<AdminUser?> GetByEmailAsync(string email);
}