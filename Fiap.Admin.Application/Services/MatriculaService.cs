using Fiap.Admin.Domain.Entities;
using Fiap.Admin.Application.Errors;
using Fiap.Admin.Infrastructure.Repositories;
using Fiap.Admin.Application;

namespace Fiap.Admin.Application.Services;

public class MatriculaService : IMatriculaService
{
    private readonly IMatriculaRepository _repository;

    public MatriculaService(IMatriculaRepository repository)
    {
        _repository = repository;
    }

    public async Task CreateAsync(MatriculaCreateDto dto)
    {
        if (await _repository.ExistsAsync(dto.AlunoId, dto.TurmaId))
            throw new ConflictException("Aluno já está matriculado nesta turma");

        var matricula = new Matricula
        {
            AlunoId = dto.AlunoId,
            TurmaId = dto.TurmaId,
            DataMatricula = DateOnly.FromDateTime(DateTime.Now),
            Status = 1
        };

        matricula.Id = Guid.NewGuid();
        await _repository.CreateAsync(matricula);
    }

    public async Task DeleteAsync(Guid alunoId, Guid turmaId)
    {
        if (!await _repository.ExistsAsync(alunoId, turmaId))
            throw new NotFoundException("Matrícula não encontrada");

        await _repository.DeleteAsync(alunoId, turmaId);
    }

    public async Task<PagedResult<AlunoListItemDto>> ListAlunosDaTurmaAsync(Guid turmaId, int page, int pageSize)
    {
        var (alunos, total) = await _repository.ListAlunosDaTurmaAsync(turmaId, page, pageSize);
        
        return new PagedResult<AlunoListItemDto>
        {
            Items = alunos.Select(a => new AlunoListItemDto(
                a.Id, a.Nome, a.DataNascimento, a.Cpf, a.Email, a.CreatedAt)),
            Page = page,
            PageSize = pageSize,
            Total = total
        };
    }
}