-- ============================================================
--  Script de criação da base de dados UNASP
--  Tabela: Temakaria2
--  Executar no SQL Server Management Studio (SSMS) ou
--  no Query Editor do Visual Studio
-- ============================================================

-- 1. Criar a base de dados (se ainda não existir)
IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = N'UNASP')
BEGIN
    CREATE DATABASE UNASP;
END
GO

USE UNASP;
GO

-- 2. Criar a tabela Temakaria2 (se ainda não existir)
IF NOT EXISTS (
    SELECT * FROM INFORMATION_SCHEMA.TABLES
    WHERE TABLE_NAME = 'Temakaria2'
)
BEGIN
    CREATE TABLE Temakaria2 (
        ID           INT            IDENTITY(1,1)  NOT NULL  PRIMARY KEY,
        Nome         NVARCHAR(100)                 NOT NULL,
        Telefone     NVARCHAR(20)                  NULL,
        Email        NVARCHAR(100)                 NULL,
        DataNasc     DATE                           NULL,
        Morada       NVARCHAR(200)                 NULL,
        CodigoPostal NVARCHAR(10)                  NULL,
        NIF          NVARCHAR(9)                   NULL
    );
END
GO

-- 3. Inserir dados de exemplo
IF NOT EXISTS (SELECT 1 FROM Temakaria2)
BEGIN
    INSERT INTO Temakaria2 (Nome, Telefone, Email, DataNasc, Morada, CodigoPostal, NIF)
    VALUES
        ('Ana Ferreira',   '912 345 678', 'ana@email.pt',    '1992-03-15', 'Rua das Flores, 12',          '1000-001', '123456789'),
        ('Bruno Santos',   '923 456 789', 'bruno@email.pt',  '1988-07-22', 'Avenida da Liberdade, 45',    '1250-096', '234567891'),
        ('Carla Oliveira', '934 567 890', 'carla@email.pt',  '1995-11-08', 'Largo do Chiado, 3',          '1200-109', '345678912'),
        ('David Costa',    '945 678 901', 'david@email.pt',  '1980-05-30', 'Rua Augusta, 67',             '1100-053', '456789123'),
        ('Eva Rodrigues',  '956 789 012', 'eva@email.pt',    '2000-09-14', 'Praça do Comércio, 8',        '1100-148', '567891234');
END
GO

-- 4. Verificar resultado
SELECT * FROM Temakaria2;
GO
