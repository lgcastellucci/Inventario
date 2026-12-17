-- Script de criação das tabelas do sistema de inventário
-- As tabelas começam com o prefixo INV_ para indicar que pertencem ao módulo de inventário

CREATE TABLE INV_Usuario (
  Id INT IDENTITY PRIMARY KEY,
  Usuario NVARCHAR(100) NOT NULL UNIQUE,
  Nome NVARCHAR(255) NOT NULL,
  Senha NVARCHAR(255) NOT NULL
);

CREATE TABLE INV_LogAcesso (
  Id BIGINT IDENTITY PRIMARY KEY,
  Usuario NVARCHAR(100) NOT NULL,
  Pagina NVARCHAR(MAX) NOT NULL,
  Metodo NVARCHAR(MAX) NOT NULL,
  DataHora DATETIME2 NOT NULL
);

CREATE INDEX IX_INV_LogAcesso_DataHora ON INV_LogAcesso (DataHora DESC);

CREATE TABLE INV_Veiculo (
  Id INT IDENTITY PRIMARY KEY,
  Chassi VARCHAR(30) NOT NULL UNIQUE,
  Observacao NVARCHAR(200) NULL
);

CREATE TABLE INV_Local (
  Id INT IDENTITY PRIMARY KEY,
  Nome NVARCHAR(80) NOT NULL,
  Cidade NVARCHAR(60) NOT NULL,
  Ativo BIT NOT NULL DEFAULT 1,
  CONSTRAINT UQ_INV_Local_Nome_Cidade UNIQUE (Nome, Cidade)
);

CREATE TABLE INV_Movimentacao (
  Id INT IDENTITY PRIMARY KEY,
  VeiculoId INT NOT NULL REFERENCES INV_Veiculo(Id),
  LocalId INT NOT NULL REFERENCES INV_Local(Id),
  UsuarioId INT NULL REFERENCES INV_Usuario(Id),
  DataHora DATETIME NOT NULL,
  Observacao NVARCHAR(200) NULL,
  Cancelada BIT NOT NULL DEFAULT 0
);

CREATE INDEX IX_INV_Movimentacao ON INV_Movimentacao (VeiculoId, DataHora DESC, Id DESC);

CREATE TABLE INV_Movimentacao_Imagens (
  Id INT IDENTITY PRIMARY KEY,
  MovimentacaoId INT NOT NULL REFERENCES INV_Movimentacao(Id),
  ContentType VARCHAR(50) NOT NULL,
  ImagemBase64 VARCHAR(MAX) NOT NULL
);

CREATE INDEX IX_INV_Movimentacao_Imagens ON INV_Movimentacao_Imagens (MovimentacaoId);
GO

CREATE VIEW INV_vwLocalAtual AS
SELECT VeiculoId, LocalId, DataHora FROM (
  SELECT VeiculoId, LocalId, DataHora,
         ROW_NUMBER() OVER (PARTITION BY VeiculoId ORDER BY DataHora DESC, Id DESC) AS N
  FROM INV_Movimentacao WHERE Cancelada = 0) t
WHERE N = 1;
GO


insert into INV_Usuario (Usuario, Senha, Nome) values ('admin', '123', 'Administrador');

