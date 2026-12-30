-- MathEasyDB : étudiants, chapitres, exercices, tentatives et réponses.
-- À exécuter dans SQL Server (SSMS, Azure Data Studio ou sqlcmd). Peut être relancé sans risque.

IF DB_ID(N'MathEasyDB') IS NULL
    CREATE DATABASE MathEasyDB;
GO

USE MathEasyDB;
GO

IF OBJECT_ID(N'dbo.Etudiants') IS NULL
CREATE TABLE dbo.Etudiants (
    EtudiantId INT IDENTITY PRIMARY KEY,
    Nom        NVARCHAR(100) NOT NULL,
    Prenom     NVARCHAR(100) NOT NULL,
    Email      NVARCHAR(255) NOT NULL UNIQUE,
    Niveau     NVARCHAR(50)  NOT NULL
);

IF OBJECT_ID(N'dbo.Chapitres') IS NULL
CREATE TABLE dbo.Chapitres (
    ChapitreId INT IDENTITY PRIMARY KEY,
    Titre      NVARCHAR(150) NOT NULL UNIQUE,
    Domaine    NVARCHAR(50)  NOT NULL
);

IF OBJECT_ID(N'dbo.Exercices') IS NULL
CREATE TABLE dbo.Exercices (
    ExerciceId      INT IDENTITY PRIMARY KEY,
    ChapitreId      INT NOT NULL REFERENCES dbo.Chapitres(ChapitreId) ON DELETE CASCADE,
    Enonce          NVARCHAR(500) NOT NULL,
    ReponseCorrecte NVARCHAR(200) NOT NULL
);

IF OBJECT_ID(N'dbo.Tentatives') IS NULL
CREATE TABLE dbo.Tentatives (
    TentativeId   INT IDENTITY PRIMARY KEY,
    EtudiantId    INT NOT NULL REFERENCES dbo.Etudiants(EtudiantId) ON DELETE CASCADE,
    ChapitreId    INT NOT NULL REFERENCES dbo.Chapitres(ChapitreId),
    DateTentative DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    Score         DECIMAL(5, 2) NOT NULL CHECK (Score BETWEEN 0 AND 100)
);

IF OBJECT_ID(N'dbo.Reponses') IS NULL
CREATE TABLE dbo.Reponses (
    ReponseId     INT IDENTITY PRIMARY KEY,
    TentativeId   INT NOT NULL REFERENCES dbo.Tentatives(TentativeId) ON DELETE CASCADE,
    ExerciceId    INT NOT NULL REFERENCES dbo.Exercices(ExerciceId),
    ReponseDonnee NVARCHAR(200) NOT NULL,
    EstCorrecte   BIT NOT NULL
);
GO

-- Données de départ
IF NOT EXISTS (SELECT 1 FROM dbo.Chapitres)
BEGIN
    INSERT INTO dbo.Etudiants (Nom, Prenom, Email, Niveau) VALUES
        (N'R.', N'Maya', N'maya@example.com', N'Lycée'),
        (N'Test', N'Étudiant', N'etudiant@example.com', N'Licence');

    INSERT INTO dbo.Chapitres (Titre, Domaine) VALUES
        (N'Équations du premier degré', N'Algèbre'),
        (N'Nombres complexes', N'Algèbre'),
        (N'Dérivées', N'Analyse');

    INSERT INTO dbo.Exercices (ChapitreId, Enonce, ReponseCorrecte)
    SELECT c.ChapitreId, v.Enonce, v.Reponse
    FROM (VALUES
        (N'Équations du premier degré', N'Résoudre 2x + 3 = 4x + 5. x = ?', N'-1'),
        (N'Équations du premier degré', N'Résoudre 3x - 6 = 0. x = ?', N'2'),
        (N'Nombres complexes', N'Module de z = 3 + 4i ?', N'5'),
        (N'Nombres complexes', N'Conjugué de z = 1 + 2i ?', N'1-2i'),
        (N'Dérivées', N'Dérivée de f(x) = x² ?', N'2x'),
        (N'Dérivées', N'Dérivée de f(x) = sin(x) ?', N'cos(x)')
    ) AS v (Titre, Enonce, Reponse)
    JOIN dbo.Chapitres c ON c.Titre = v.Titre;
END
GO

-- Procédure de la question 5 : recherche une table par son nom (ou une partie).
CREATE OR ALTER PROCEDURE dbo.RechercherUneTable
    @NomTable NVARCHAR(128)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT TABLE_SCHEMA, TABLE_NAME
    FROM INFORMATION_SCHEMA.TABLES
    WHERE TABLE_TYPE = 'BASE TABLE'
      AND TABLE_NAME LIKE N'%' + @NomTable + N'%'
    ORDER BY TABLE_NAME;
END
GO

-- Question 4 : liste des tables
SELECT TABLE_SCHEMA, TABLE_NAME
FROM INFORMATION_SCHEMA.TABLES
WHERE TABLE_TYPE = 'BASE TABLE'
ORDER BY TABLE_NAME;
GO

-- Question 5 : la procédure existe-t-elle ?
SELECT * FROM sys.procedures WHERE name = 'RechercherUneTable';
GO

EXEC dbo.RechercherUneTable @NomTable = N'Exercice';
GO
