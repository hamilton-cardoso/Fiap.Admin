namespace Fiap.Admin.Domain.Entities;

public class Matricula
{
    public Guid Id { get; set; }
    public Guid AlunoId { get; set; }
    public Guid TurmaId { get; set; }
    public DateOnly DataMatricula { get; set; }
    public byte Status { get; set; } = 1; // 1=Ativa, 0=Cancelada
    
    public Aluno Aluno { get; set; } = null!;
    public Turma Turma { get; set; } = null!;
}