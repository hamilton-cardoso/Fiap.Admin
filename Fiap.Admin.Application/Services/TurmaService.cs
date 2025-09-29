using Fiap.Admin.Domain.Entities;
using Fiap.Admin.Application.Errors;
using Fiap.Admin.Application.Validation;
using Fiap.Admin.Infrastructure.Repositories;
using Fiap.Admin.Application;

namespace Fiap.Admin.Application.Services;

public class TurmaService : ITurmaService
{
    private readonly ITurmaRepository _repository;

    public TurmaService(ITurmaRepository repository)
    {
        _repository = repository;
    }

    public async Task<PagedResult<TurmaListItemDto>> ListAsync(int page, int pageSize)
    {
        var (turmas, total) = await _repository.ListAsync(page, pageSize);
        
        return new PagedResult<TurmaListItemDto>
        {
            Items = turmas.Select(t => new TurmaListItemDto(
                t.Turma.Id, t.Turma.Nome, t.Turma.Descricao, t.AlunosCount, t.Turma.CreatedAt)),
            Page = page,
            PageSize = pageSize,
            Total = total
        };
    }

    public async Task<TurmaListItemDto> CreateAsync(TurmaCreateDto dto)
    {
        Validators.ValidateTurma(dto);

        var turma = new Turma
        {
            Nome = dto.Nome,
            Descricao = dto.Descricao,
            CreatedAt = DateTime.UtcNow
        };

        turma.Id = Guid.NewGuid();
        await _repository.CreateAsync(turma);

        return new TurmaListItemDto(
            turma.Id, turma.Nome, turma.Descricao, 0, turma.CreatedAt);
    }

    public async Task<TurmaListItemDto> GetAsync(Guid id)
    {
        var turma = await _repository.GetAsync(id);
        if (turma == null)
            throw new NotFoundException("Turma não encontrada");

        return new TurmaListItemDto(
            turma.Id, turma.Nome, turma.Descricao, 0, turma.CreatedAt);
    }

    public async Task<TurmaListItemDto> UpdateAsync(Guid id, TurmaUpdateDto dto)
    {
        var turma = await _repository.GetAsync(id);
        if (turma == null)
            throw new NotFoundException("Turma não encontrada");

        Validators.ValidateTurma(dto);

        turma.Nome = dto.Nome;
        turma.Descricao = dto.Descricao;
        turma.UpdatedAt = DateTime.UtcNow;

        await _repository.UpdateAsync(turma);

        return new TurmaListItemDto(
            turma.Id, turma.Nome, turma.Descricao, 0, turma.CreatedAt);
    }

    public async Task DeleteAsync(Guid id)
    {
        var turma = await _repository.GetAsync(id);
        if (turma == null)
            throw new NotFoundException("Turma não encontrada");

        await _repository.DeleteAsync(id);
    }
}