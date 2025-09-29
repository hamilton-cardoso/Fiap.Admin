# Como executar com Docker

## Pré-requisitos
- Docker Desktop instalado
- Docker Compose

## Executar

```bash
# Subir os serviços
docker-compose up -d

# Ver logs
docker-compose logs -f

# Parar os serviços
docker-compose down
```

## Acessos

- **API**: http://localhost:8080
- **Swagger**: http://localhost:8080/swagger
- **SQL Server**: localhost:1433
  - User: sa
  - Password: Admin@123456

## Login

Use as credenciais no endpoint `/api/v1/auth/login`:

**Admin:**
```json
{
  "email": "admin@fiap.com.br",
  "senha": "Admin@123"
}
```

**Alunos de exemplo:**
```json
{
  "email": "joao@email.com",
  "senha": "Aluno@123"
}
```

## Observações

- O banco será criado automaticamente na primeira execução
- O script init-db.sql é executado automaticamente
- Os dados ficam persistidos no volume Docker
- Para resetar: `docker-compose down -v`
- Aguarde o healthcheck do SQL Server antes da API subir