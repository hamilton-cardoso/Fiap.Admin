namespace Fiap.Admin.Application;

public record AlunoCreateDto(
    string Nome,
    DateOnly DataNascimento,
    string Cpf,
    string Email,
    string Senha
);

public record AlunoUpdateDto(
    string Nome,
    DateOnly DataNascimento,
    string Email
);

public record AlunoListItemDto(
    Guid Id,
    string Nome,
    DateOnly DataNascimento,
    string Cpf,
    string Email,
    DateTime CreatedAt
);

public record TurmaCreateDto(
    string Nome,
    string? Descricao
);

public record TurmaUpdateDto(
    string Nome,
    string? Descricao
);

public record TurmaListItemDto(
    Guid Id,
    string Nome,
    string? Descricao,
    int AlunosCount,
    DateTime CreatedAt
);

public record MatriculaCreateDto(
    Guid AlunoId,
    Guid TurmaId
);

public record LoginRequest(
    string Email,
    string Password
);

public record LoginResponse(
    string Token,
    DateTime ExpiresAt
);

public class PagedResult<T>
{
    public IEnumerable<T> Items { get; set; } = new List<T>();
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int Total { get; set; }
    public int TotalPages => (int)Math.Ceiling((double)Total / PageSize);
}