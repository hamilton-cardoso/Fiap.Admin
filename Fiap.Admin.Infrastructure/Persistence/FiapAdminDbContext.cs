using Microsoft.EntityFrameworkCore;
using Fiap.Admin.Domain.Entities;

namespace Fiap.Admin.Infrastructure.Persistence;

public class FiapAdminDbContext : DbContext
{
    public FiapAdminDbContext(DbContextOptions<FiapAdminDbContext> options) : base(options) { }

    public DbSet<Aluno> Alunos { get; set; }
    public DbSet<Turma> Turmas { get; set; }
    public DbSet<Matricula> Matriculas { get; set; }
    public DbSet<AdminUser> AdminUsers { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Aluno
        modelBuilder.Entity<Aluno>(entity =>
        {
            entity.ToTable("Alunos");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Nome).IsRequired().HasMaxLength(200);
            entity.Property(e => e.Cpf).IsRequired().HasMaxLength(11);
            entity.Property(e => e.Email).IsRequired().HasMaxLength(200);
            entity.Property(e => e.SenhaHash).IsRequired();
            
            entity.HasIndex(e => e.Cpf).IsUnique();
            entity.HasIndex(e => e.Email).IsUnique();
            entity.HasIndex(e => e.Nome);
        });

        // Turma
        modelBuilder.Entity<Turma>(entity =>
        {
            entity.ToTable("Turmas");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Nome).IsRequired().HasMaxLength(200);
            entity.Property(e => e.Descricao).HasMaxLength(500);
            
            entity.HasIndex(e => e.Nome).IsUnique();
        });

        // Matricula
        modelBuilder.Entity<Matricula>(entity =>
        {
            entity.ToTable("Matriculas");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Status).HasDefaultValue((byte)1);
            
            entity.HasIndex(e => new { e.AlunoId, e.TurmaId }).IsUnique();
            
            entity.HasOne(e => e.Aluno)
                .WithMany(a => a.Matriculas)
                .HasForeignKey(e => e.AlunoId)
                .OnDelete(DeleteBehavior.Cascade);
                
            entity.HasOne(e => e.Turma)
                .WithMany(t => t.Matriculas)
                .HasForeignKey(e => e.TurmaId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // AdminUser
        modelBuilder.Entity<AdminUser>(entity =>
        {
            entity.ToTable("AdminUsers");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Email).IsRequired().HasMaxLength(200);
            entity.Property(e => e.PasswordHash).HasColumnName("SenhaHash").IsRequired();
            entity.Property(e => e.Roles).HasColumnName("Role").HasDefaultValue("Admin");
            
            entity.HasIndex(e => e.Email).IsUnique();
        });
    }
}