# FIAP Admin API

API RESTful para gerenciamento de alunos, turmas e matrículas da FIAP.

## Tecnologias

- .NET 8
- Entity Framework Core
- SQL Server
- JWT Authentication
- Swagger/OpenAPI
- xUnit, FluentAssertions, NSubstitute

## Arquitetura

Projeto segue Clean Architecture com:

- **Domain**: Entidades de negócio
- **Application**: DTOs, Services, Validações, Exceções
- **Infrastructure**: Repositórios, DbContext
- **Api**: Controllers, Autenticação, Swagger

## Pré-requisitos

- .NET 8 SDK
- SQL Server (local ou Docker)
- Visual Studio 2022 ou VS Code

## Configuração

### 1. Banco de Dados

Execute o script `docs/dump.sql` no SQL Server para criar o banco e dados iniciais.

**Importante**: Substitua `--SUBSTITUIR-PELO-HASH--` pelos hashes reais das senhas:
- Admin: `admin@fiap.com.br` / `Admin@123`
- Alunos: senhas de exemplo precisam ser hasheadas

### 2. Connection String

Ajuste a connection string em `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "Default": "Server=localhost,1433;Database=FiapAdmin;User Id=sa;Password=SuaSenha;TrustServerCertificate=True;"
  }
}
```

### 3. JWT

Configure a chave JWT em `appsettings.json` (use uma chave forte em produção):

```json
{
  "Jwt": {
    "Key": "sua-chave-secreta-super-forte-aqui",
    "Issuer": "fiap.local",
    "Audience": "fiap.local",
    "ExpiresMinutes": 60
  }
}
```

## Execução

```bash
# Restaurar dependências
dotnet restore

# Executar API
dotnet run --project Fiap.Admin.Api

# Executar testes
dotnet test
```

A API estará disponível em `https://localhost:7000` (ou porta configurada).

## Endpoints

### Autenticação

- `POST /api/v1/auth/login` - Login (retorna JWT)

### Alunos (requer autenticação)

- `GET /api/v1/alunos` - Listar alunos (paginado, busca por nome)
- `GET /api/v1/alunos/{id}` - Obter aluno
- `POST /api/v1/alunos` - Criar aluno
- `PUT /api/v1/alunos/{id}` - Atualizar aluno
- `DELETE /api/v1/alunos/{id}` - Excluir aluno

### Turmas (requer autenticação)

- `GET /api/v1/turmas` - Listar turmas (com contagem de alunos)
- `GET /api/v1/turmas/{id}` - Obter turma
- `POST /api/v1/turmas` - Criar turma
- `PUT /api/v1/turmas/{id}` - Atualizar turma
- `DELETE /api/v1/turmas/{id}` - Excluir turma

### Matrículas (requer autenticação)

- `POST /api/v1/matriculas` - Matricular aluno
- `DELETE /api/v1/matriculas/{alunoId}/{turmaId}` - Cancelar matrícula
- `GET /api/v1/matriculas/turma/{turmaId}/alunos` - Listar alunos da turma

## Swagger

Acesse `https://localhost:7000/swagger` para documentação interativa.

Use o botão "Authorize" para autenticar com JWT.

## Validações Implementadas

- **RF03**: Nome mínimo 3 caracteres
- **RF04**: Campos obrigatórios, CPF 11 dígitos, email com @
- **RF05**: Matrícula única por aluno/turma
- **RF06**: Aluno único por CPF/email
- **RF07/RF08**: Senha forte + hash seguro
- **RF09**: Busca por nome
- **RF10**: JWT obrigatório (exceto login)

## Paginação

Todas as listagens suportam:
- `page`: número da página (padrão: 1)
- `pageSize`: itens por página (padrão: 10)

## Tratamento de Erros

- **400**: Validação (ValidationException)
- **401**: Não autenticado
- **403**: Não autorizado
- **404**: Não encontrado (NotFoundException)
- **409**: Conflito (ConflictException)
- **500**: Erro interno

## Testes

```bash
# Executar todos os testes
dotnet test

# Com cobertura
dotnet test --collect:"XPlat Code Coverage"
```

Testes incluem:
- Validação de senha forte
- Prevenção de duplicatas (CPF/email/matrícula)
- Cenários de sucesso e erro

## Estrutura do Projeto

```
Fiap.Admin/
├── Fiap.Admin.Api/          # Controllers, Auth, Swagger
├── Fiap.Admin.Application/  # Services, DTOs, Validações
├── Fiap.Admin.Domain/       # Entidades
├── Fiap.Admin.Infrastructure/ # Repositórios, DbContext
├── Fiap.Admin.UnitTests/    # Testes unitários
└── docs/                    # Scripts SQL
```

## Próximos Passos

Para produção, considere:

1. Configurar HTTPS com certificados válidos
2. Usar Azure Key Vault para secrets
3. Implementar logging estruturado
4. Adicionar health checks
5. Configurar CI/CD
6. Implementar rate limiting
7. Adicionar monitoramento (Application Insights)