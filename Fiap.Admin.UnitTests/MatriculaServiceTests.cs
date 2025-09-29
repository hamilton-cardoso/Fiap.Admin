using FluentAssertions;
using NSubstitute;
using Fiap.Admin.Application;
using Fiap.Admin.Application.Errors;
using Fiap.Admin.Application.Services;
using Fiap.Admin.Infrastructure.Repositories;

namespace Fiap.Admin.UnitTests;

public class MatriculaServiceTests
{
    private readonly IMatriculaRepository _mockRepository;
    private readonly MatriculaService _service;

    public MatriculaServiceTests()
    {
        _mockRepository = Substitute.For<IMatriculaRepository>();
        _service = new MatriculaService(_mockRepository);
    }

    [Fact]
    public async Task CreateAsync_QuandoMatriculaJaExiste_DeveLancarConflictException()
    {
        // Arrange
        var dto = new MatriculaCreateDto(Guid.NewGuid(), Guid.NewGuid());

        _mockRepository.ExistsAsync(dto.AlunoId, dto.TurmaId)
            .Returns(true);

        // Act & Assert
        var act = async () => await _service.CreateAsync(dto);
        await act.Should().ThrowAsync<ConflictException>()
            .WithMessage("Aluno já está matriculado nesta turma");
    }

    [Fact]
    public async Task CreateAsync_ComDadosValidos_DeveCriarMatricula()
    {
        // Arrange
        var dto = new MatriculaCreateDto(Guid.NewGuid(), Guid.NewGuid());

        _mockRepository.ExistsAsync(dto.AlunoId, dto.TurmaId)
            .Returns(false);

        // Act
        await _service.CreateAsync(dto);

        // Assert
        await _mockRepository.Received(1).CreateAsync(Arg.Any<Fiap.Admin.Domain.Entities.Matricula>());
    }

    [Fact]
    public async Task DeleteAsync_QuandoMatriculaNaoExiste_DeveLancarNotFoundException()
    {
        // Arrange
        _mockRepository.ExistsAsync(1, 1).Returns(false);

        // Act & Assert
        var act = async () => await _service.DeleteAsync(1, 1);
        await act.Should().ThrowAsync<NotFoundException>()
            .WithMessage("Matrícula não encontrada");
    }
}