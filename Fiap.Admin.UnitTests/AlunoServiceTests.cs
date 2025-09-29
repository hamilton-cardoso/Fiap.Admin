using FluentAssertions;
using Microsoft.AspNetCore.Identity;
using NSubstitute;
using Fiap.Admin.Application;
using Fiap.Admin.Application.Errors;
using Fiap.Admin.Application.Services;
using Fiap.Admin.Domain.Entities;
using Fiap.Admin.Infrastructure.Repositories;

namespace Fiap.Admin.UnitTests;

public class AlunoServiceTests
{
    private readonly IAlunoRepository _mockRepository;
    private readonly IPasswordHasher<AdminUser> _mockPasswordHasher;
    private readonly AlunoService _service;

    public AlunoServiceTests()
    {
        _mockRepository = Substitute.For<IAlunoRepository>();
        _mockPasswordHasher = Substitute.For<IPasswordHasher<AdminUser>>();
        _service = new AlunoService(_mockRepository, _mockPasswordHasher);
    }

    [Fact]
    public async Task CreateAsync_QuandoCpfJaExiste_DeveLancarConflictException()
    {
        // Arrange
        var dto = new AlunoCreateDto(
            "João Silva",
            new DateOnly(1990, 1, 1),
            "12345678901",
            "joao@email.com",
            "MinhaSenh@123"
        );

        _mockRepository.ExistsByCpfOrEmailAsync(dto.Cpf, dto.Email)
            .Returns(true);

        // Act & Assert
        var act = async () => await _service.CreateAsync(dto);
        await act.Should().ThrowAsync<ConflictException>()
            .WithMessage("Aluno já existe com este CPF ou e-mail");
    }

    [Fact]
    public async Task CreateAsync_QuandoEmailJaExiste_DeveLancarConflictException()
    {
        // Arrange
        var dto = new AlunoCreateDto(
            "Maria Santos",
            new DateOnly(1995, 5, 15),
            "98765432109",
            "maria@email.com",
            "OutraSenh@456"
        );

        _mockRepository.ExistsByCpfOrEmailAsync(dto.Cpf, dto.Email)
            .Returns(true);

        // Act & Assert
        var act = async () => await _service.CreateAsync(dto);
        await act.Should().ThrowAsync<ConflictException>()
            .WithMessage("Aluno já existe com este CPF ou e-mail");
    }

    [Fact]
    public async Task CreateAsync_ComDadosValidos_DeveCriarAluno()
    {
        // Arrange
        var dto = new AlunoCreateDto(
            "Pedro Oliveira",
            new DateOnly(1992, 8, 20),
            "11122233344",
            "pedro@email.com",
            "ValidSenh@789"
        );

        _mockRepository.ExistsByCpfOrEmailAsync(dto.Cpf, dto.Email)
            .Returns(false);

        _mockPasswordHasher.HashPassword(Arg.Any<AdminUser>(), dto.Senha)
            .Returns("hashed_password");

        _mockRepository.CreateAsync(Arg.Any<Aluno>())
            .Returns(Task.CompletedTask)
            .AndDoes(callInfo =>
            {
                var aluno = callInfo.Arg<Aluno>();
                aluno.Id = 1; // Simula ID gerado pelo banco
            });

        // Act
        var resultado = await _service.CreateAsync(dto);

        // Assert
        resultado.Should().NotBeNull();
        resultado.Nome.Should().Be(dto.Nome);
        resultado.Cpf.Should().Be(dto.Cpf);
        resultado.Email.Should().Be(dto.Email);
        
        await _mockRepository.Received(1).CreateAsync(Arg.Any<Aluno>());
    }
}