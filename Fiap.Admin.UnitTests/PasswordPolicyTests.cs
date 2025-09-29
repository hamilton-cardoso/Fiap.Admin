using System.Text.RegularExpressions;
using FluentAssertions;
using Fiap.Admin.Application.Validation;

namespace Fiap.Admin.UnitTests;

public class PasswordPolicyTests
{
    [Fact]
    public void SenhaForte_DevePassarNaValidacao()
    {
        // Arrange
        var senhaForte = "MinhaSenh@123";

        // Act
        var resultado = Regex.IsMatch(senhaForte, PasswordPolicy.Pattern);

        // Assert
        resultado.Should().BeTrue();
    }

    [Theory]
    [InlineData("123456")] // Sem letras e símbolos
    [InlineData("senha123")] // Sem maiúscula e símbolos
    [InlineData("SENHA123")] // Sem minúscula e símbolos
    [InlineData("Senha@")] // Menos de 8 caracteres
    [InlineData("SenhaForte")] // Sem números e símbolos
    public void SenhaFraca_DeveFalharNaValidacao(string senhaFraca)
    {
        // Act
        var resultado = Regex.IsMatch(senhaFraca, PasswordPolicy.Pattern);

        // Assert
        resultado.Should().BeFalse();
    }
}