using System.Text.RegularExpressions;
using Fiap.Admin.Application.Errors;
using Fiap.Admin.Application;

namespace Fiap.Admin.Application.Validation;

public static class PasswordPolicy
{
    public const string Pattern = @"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[^\w\s]).{8,}$";
}

public static class Validators
{
    public static void ValidateAlunoCreate(AlunoCreateDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Nome) || dto.Nome.Length < 3)
            throw new ValidationException("Nome", "deve ter no mínimo 3 caracteres");

        if (string.IsNullOrWhiteSpace(dto.Cpf) || dto.Cpf.Length != 11 || !dto.Cpf.All(char.IsDigit))
            throw new ValidationException("Cpf", "deve ter exatamente 11 dígitos numéricos");

        if (string.IsNullOrWhiteSpace(dto.Email) || !dto.Email.Contains('@'))
            throw new ValidationException("Email", "deve conter o caractere @");

        if (string.IsNullOrWhiteSpace(dto.Senha) || !Regex.IsMatch(dto.Senha, PasswordPolicy.Pattern))
            throw new ValidationException("Senha", "deve ter no mínimo 8 caracteres, contendo letras maiúsculas, minúsculas, números e símbolos especiais");
    }

    public static void ValidateTurma(TurmaCreateDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Nome) || dto.Nome.Length < 3)
            throw new ValidationException("Nome", "deve ter no mínimo 3 caracteres");
    }

    public static void ValidateTurma(TurmaUpdateDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Nome) || dto.Nome.Length < 3)
            throw new ValidationException("Nome", "deve ter no mínimo 3 caracteres");
    }
}