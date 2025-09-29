-- Criação do banco de dados
IF NOT EXISTS (SELECT * FROM sys.databases WHERE name = 'FiapAdmin')
BEGIN
    CREATE DATABASE FiapAdmin;
END
GO

USE FiapAdmin;
GO

-- Tabela AdminUsers
CREATE TABLE AdminUsers (
    Id uniqueidentifier PRIMARY KEY DEFAULT NEWID(),
    Email nvarchar(200) NOT NULL,
    PasswordHash nvarchar(max) NOT NULL,
    Roles nvarchar(50) NOT NULL DEFAULT 'Admin'
);

CREATE UNIQUE INDEX IX_AdminUsers_Email ON AdminUsers (Email);

-- Tabela Alunos
CREATE TABLE Alunos (
    Id uniqueidentifier PRIMARY KEY DEFAULT NEWID(),
    Nome nvarchar(200) NOT NULL,
    DataNascimento date NOT NULL,
    Cpf nvarchar(11) NOT NULL,
    Email nvarchar(200) NOT NULL,
    SenhaHash nvarchar(max) NOT NULL,
    CreatedAt datetime2 NOT NULL,
    UpdatedAt datetime2 NULL
);

CREATE UNIQUE INDEX IX_Alunos_Cpf ON Alunos (Cpf);
CREATE UNIQUE INDEX IX_Alunos_Email ON Alunos (Email);
CREATE INDEX IX_Alunos_Nome ON Alunos (Nome);

-- Tabela Turmas
CREATE TABLE Turmas (
    Id uniqueidentifier PRIMARY KEY DEFAULT NEWID(),
    Nome nvarchar(200) NOT NULL,
    Descricao nvarchar(500) NULL,
    CreatedAt datetime2 NOT NULL,
    UpdatedAt datetime2 NULL
);

CREATE UNIQUE INDEX IX_Turmas_Nome ON Turmas (Nome);

-- Tabela Matriculas
CREATE TABLE Matriculas (
    Id uniqueidentifier PRIMARY KEY DEFAULT NEWID(),
    AlunoId uniqueidentifier NOT NULL,
    TurmaId uniqueidentifier NOT NULL,
    DataMatricula date NOT NULL,
    Status tinyint NOT NULL DEFAULT 1,
    CONSTRAINT FK_Matriculas_Alunos FOREIGN KEY (AlunoId) REFERENCES Alunos(Id) ON DELETE CASCADE,
    CONSTRAINT FK_Matriculas_Turmas FOREIGN KEY (TurmaId) REFERENCES Turmas(Id) ON DELETE CASCADE
);

CREATE UNIQUE INDEX IX_Matriculas_AlunoId_TurmaId ON Matriculas (AlunoId, TurmaId);

-- Inserção do usuário administrador inicial
-- Senha: Admin@123 (deve ser substituída pelo hash real)
INSERT INTO AdminUsers (Email, PasswordHash, Roles)
VALUES ('admin@fiap.com.br', '--SUBSTITUIR-PELO-HASH--', 'Admin');

-- Dados de exemplo para Turmas
INSERT INTO Turmas (Nome, Descricao, CreatedAt)
VALUES 
    ('Análise e Desenvolvimento de Sistemas', 'Curso superior de tecnologia em ADS', GETUTCDATE()),
    ('Ciência da Computação', 'Bacharelado em Ciência da Computação', GETUTCDATE()),
    ('Engenharia de Software', 'Bacharelado em Engenharia de Software', GETUTCDATE());

-- Dados de exemplo para Alunos
INSERT INTO Alunos (Nome, DataNascimento, Cpf, Email, SenhaHash, CreatedAt)
VALUES 
    ('João Silva', '1995-05-15', '12345678901', 'joao.silva@email.com', '--SUBSTITUIR-PELO-HASH--', GETUTCDATE()),
    ('Maria Santos', '1998-08-22', '98765432109', 'maria.santos@email.com', '--SUBSTITUIR-PELO-HASH--', GETUTCDATE()),
    ('Pedro Oliveira', '1997-12-10', '11122233344', 'pedro.oliveira@email.com', '--SUBSTITUIR-PELO-HASH--', GETUTCDATE());

-- Dados de exemplo para Matrículas
INSERT INTO Matriculas (AlunoId, TurmaId, DataMatricula, Status)
VALUES 
    (1, 1, GETDATE(), 1),
    (2, 2, GETDATE(), 1),
    (3, 1, GETDATE(), 1);

GO