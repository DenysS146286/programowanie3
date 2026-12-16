-- Etap 5 - skrypt tworzacy baze Biblioteka (dane = DaneStartowe z Etapu 2)
IF DB_ID(N'Biblioteka') IS NULL
    CREATE DATABASE Biblioteka;
GO
USE Biblioteka;
GO
 
DROP TABLE IF EXISTS dbo.Ksiazki;
DROP TABLE IF EXISTS dbo.Kategorie;
GO
 
CREATE TABLE dbo.Kategorie
(
    Id    INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Kategorie PRIMARY KEY,
    Nazwa NVARCHAR(100)     NOT NULL CONSTRAINT UQ_Kategorie_Nazwa UNIQUE
);
 
CREATE TABLE dbo.Ksiazki
(
    Id          INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Ksiazki PRIMARY KEY,
    Tytul       NVARCHAR(200)     NOT NULL,
    Autor       NVARCHAR(150)     NOT NULL,
    RokWydania  INT               NULL,
    KategoriaId INT               NOT NULL
        CONSTRAINT FK_Ksiazki_Kategorie REFERENCES dbo.Kategorie(Id),
    Przeczytana BIT               NOT NULL CONSTRAINT DF_Ksiazki_Przeczytana DEFAULT 0
);
GO
 
-- tabele swiezo utworzone -> IDENTITY nada Id 1..n w tej samej kolejnosci co w Etapie 2
INSERT INTO dbo.Kategorie (Nazwa) VALUES
(N'Fantastyka'), (N'Kryminal'), (N'IT'), (N'Historia');
 
INSERT INTO dbo.Ksiazki (Tytul, Autor, RokWydania, KategoriaId, Przeczytana) VALUES
(N'Wiedzmin',                      N'Sapkowski', 1990, 1, 1),
(N'Hobbit',                        N'Tolkien',   1937, 1, 1),
(N'Solaris',                       N'Lem',       1961, 1, 0),
(N'Morderstwo w Orient Expressie', N'Christie',  1934, 2, 0),
(N'Pies Baskerville''ow',          N'Doyle',     1902, 2, 1),
(N'Kryminal bez daty',             N'Nieznany',  NULL, 2, 0),
(N'Czysty kod',                    N'Martin',    2008, 3, 0),
(N'C# w pigulce',                  N'Albahari',  NULL, 3, 0),
(N'Pragmatyczny programista',      N'Hunt',      1999, 3, 1),
(N'Historia Polski',               N'Davies',    1981, 4, 0),
(N'Notatki z historii',            N'Anonim',    NULL, 4, 0);
GO

CREATE OR ALTER PROCEDURE dbo.StatystykiKategorii
AS
BEGIN
    SET NOCOUNT ON;
    SELECT c.Nazwa,
           COUNT(k.Id) AS Wszystkie,
           SUM(CASE WHEN k.Przeczytana = 1 THEN 1 ELSE 0 END) AS Przeczytane
    FROM dbo.Kategorie c
    LEFT JOIN dbo.Ksiazki k ON k.KategoriaId = c.Id
    GROUP BY c.Nazwa
    ORDER BY c.Nazwa;
END
GO