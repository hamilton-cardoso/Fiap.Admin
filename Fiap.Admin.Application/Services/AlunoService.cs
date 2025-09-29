using Microsoft.AspNetCore.Identity;
using Fiap.Admin.Domain.Entities;
using Fiap.Admin.Application.Errors;
using Fiap.Admin.Application.Validation;
using Fiap.Admin.Infrastructure.Repositories;
using Fiap.Admin.Application;

namespace Fiap.Admin.Application.Services;

public class AlunoService : IAlunoService
{
    private readonly IAlunoRepository _repository;
    private readonly IPasswordHasher<AdminUser> _passwordHasher;

    public AlunoService(IAlunoRepository repository, IPasswordHasher<AdminUser> passwordHasher)
    {
        _repository = repository;
        _passwordHasher = passwordHasher;
    }

    public async Task<PagedResult<AlunoListItemDto>> ListAsync(string? q, int page, int pageSize)
    {
        var (alunos, total) = await _repository.ListAsync(q, page, pageSize);
        
        return new PagedResult<AlunoListItemDto>
        {
            Items = alunos.Select(a => new AlunoListItemDto(
                a.Id, a.Nome, a.DataNascimento, a.Cpf, a.Email, a.CreatedAt)),
            Page = page,
            PageSize = pageSize,
            Total = total
        };
    }

    public async Task<AlunoListItemDto> CreateAsync(AlunoCreateDto dto)
    {
        Validators.ValidateAlunoCreate(dto);

        if (await _repository.ExistsByCpfOrEmailAsync(dto.Cpf, dto.Email))
            throw new ConflictException("Aluno já existe com este CPF ou e-mail");

        var aluno = new Aluno
        {
            Nome = dto.Nome,
            DataNascimento = dto.DataNascimento,
            Cpf = dto.Cpf,
            Email = dto.Email,
            SenhaHash = _passwordHasher.HashPassword(new AdminUser(), dto.Senha),
            CreatedAt = DateTime.UtcNow
        };

        aluno.Id = Guid.NewGuid();
        await _repository.CreateAsync(aluno);

        return new AlunoListItemDto(
            aluno.Id, aluno.Nome, aluno.DataNascimento, aluno.Cpf, aluno.Email, aluno.CreatedAt);
    }

    public async Task<AlunoListItemDto> GetAsync(Guid id)
    {
        var aluno = await _repository.GetAsync(id);
        if (aluno == null)
            throw new NotFoundException("Aluno não encontrado");

        return new AlunoListItemDto(
            aluno.Id, aluno.Nome, aluno.DataNascimento, aluno.Cpf, aluno.Email, aluno.CreatedAt);
    }

    public async Task<AlunoListItemDto> UpdateAsync(Guid id, AlunoUpdateDto dto)
    {
        var aluno = await _repository.GetAsync(id);
        if (aluno == null)
            throw new NotFoundException("Aluno não encontrado");

        if (string.IsNullOrWhiteSpace(dto.Nome) || dto.Nome.Length < 3)
            throw new ValidationException("Nome", "deve ter no mínimo 3 caracteres");

        if (string.IsNullOrWhiteSpace(dto.Email) || !dto.Email.Contains('@'))
            throw new ValidationException("Email", "deve conter o caractere @");

        aluno.Nome = dto.Nome;
        aluno.DataNascimento = dto.DataNascimento;
        aluno.Email = dto.Email;
        aluno.UpdatedAt = DateTime.UtcNow;

        await _repository.UpdateAsync(aluno);

        return new AlunoListItemDto(
            aluno.Id, aluno.Nome, aluno.DataNascimento, aluno.Cpf, aluno.Email, aluno.CreatedAt);
    }

    public async Task DeleteAsync(Guid id)
    {
        var aluno = await _repository.GetAsync(id);
        if (aluno == null)
            throw new NotFoundException("Aluno não encontrado");

        await _repository.DeleteAsync(id);
    }
}