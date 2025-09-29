USE master;
GO

IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = 'FiapAdmin')
BEGIN
    CREATE DATABASE FiapAdmin;
END
GO

USE FiapAdmin;
GO

-- Tabela AdminUsers
CREATE TABLE AdminUsers (
    Id uniqueidentifier PRIMARY KEY DEFAULT NEWID(),
    Email nvarchar(255) NOT NULL UNIQUE,
    SenhaHash nvarchar(255) NOT NULL,
    Role nvarchar(50) NOT NULL DEFAULT 'Admin',
    CreatedAt datetime2 NOT NULL DEFAULT GETUTCDATE()
);

-- Tabela Alunos
CREATE TABLE Alunos (
    Id uniqueidentifier PRIMARY KEY DEFAULT NEWID(),
    Nome nvarchar(255) NOT NULL,
    DataNascimento date NOT NULL,
    Cpf nvarchar(11) NOT NULL UNIQUE,
    Email nvarchar(255) NOT NULL UNIQUE,
    SenhaHash nvarchar(255) NOT NULL,
    CreatedAt datetime2 NOT NULL DEFAULT GETUTCDATE(),
    UpdatedAt datetime2 NULL
);

-- Tabela Turmas
CREATE TABLE Turmas (
    Id uniqueidentifier PRIMARY KEY DEFAULT NEWID(),
    Nome nvarchar(255) NOT NULL,
    Descricao nvarchar(500) NULL,
    CreatedAt datetime2 NOT NULL DEFAULT GETUTCDATE(),
    UpdatedAt datetime2 NULL
);

-- Tabela Matriculas
CREATE TABLE Matriculas (
    Id uniqueidentifier PRIMARY KEY DEFAULT NEWID(),
    AlunoId uniqueidentifier NOT NULL,
    TurmaId uniqueidentifier NOT NULL,
    DataMatricula date NOT NULL DEFAULT CAST(GETDATE() AS DATE),
    Status int NOT NULL DEFAULT 1,
    FOREIGN KEY (AlunoId) REFERENCES Alunos(Id) ON DELETE CASCADE,
    FOREIGN KEY (TurmaId) REFERENCES Turmas(Id) ON DELETE CASCADE,
    UNIQUE(AlunoId, TurmaId)
);

-- Inserir usuário admin (senha: Admin@123)
INSERT INTO AdminUsers (Email, SenhaHash, Role)
VALUES ('admin@fiap.com.br', 'AQAAAAIAAYagAAAAEGmw9OvZsO4l6d8MbNVcn+4z4hW0P2dz8leaSq4u0qkWvU9OcGIDhqvD+helo6WuRA==', 'Admin');

-- Inserir turmas de exemplo
INSERT INTO Turmas (Nome, Descricao) VALUES 
('Análise e Desenvolvimento de Sistemas', 'Curso superior de tecnologia'),
('Sistemas de Informação', 'Curso de bacharelado'),
('Ciência da Computação', 'Curso de bacharelado');

-- Inserir alunos de exemplo (senha: Aluno@123)
INSERT INTO Alunos (Nome, DataNascimento, Cpf, Email, SenhaHash) VALUES 
('João Silva', '1995-05-15', '12345678901', 'joao@email.com', 'AQAAAAIAAYagAAAAEC1tWs4BYdKJgdRsfPRCtyej7t4ck3sGa/KMIa4LKsdrvnWSjPN78kkLtQDLHjPOhA=='),
('Maria Santos', '1998-08-22', '98765432109', 'maria@email.com', 'AQAAAAIAAYagAAAAEC1tWs4BYdKJgdRsfPRCtyej7t4ck3sGa/KMIa4LKsdrvnWSjPN78kkLtQDLHjPOhA==');
GO