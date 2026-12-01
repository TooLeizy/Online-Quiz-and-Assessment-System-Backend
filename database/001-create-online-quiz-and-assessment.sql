-- Database design version 0.2.0 (Sprint 1)
-- Initial schema for a new database. The application provisions the Admin account separately.
-- GO separates batches in SQL Server tools such as SSMS and sqlcmd.
USE [master];
GO

IF DB_ID(N'OnlineQuizAndAssessment') IS NULL
    CREATE DATABASE [OnlineQuizAndAssessment];
GO

USE [OnlineQuizAndAssessment];
GO

IF DB_NAME() <> N'OnlineQuizAndAssessment'
    THROW 50000, 'The target database could not be selected.', 1;

IF OBJECT_ID(N'dbo.Users', N'U') IS NOT NULL
    OR OBJECT_ID(N'dbo.Questions', N'U') IS NOT NULL
    OR OBJECT_ID(N'dbo.QuestionOptions', N'U') IS NOT NULL
    OR OBJECT_ID(N'dbo.Quizzes', N'U') IS NOT NULL
    OR OBJECT_ID(N'dbo.QuizQuestions', N'U') IS NOT NULL
    THROW 50001, 'An application table already exists. Use a migration for an existing schema.', 1;

SET ANSI_NULLS ON;
SET ANSI_PADDING ON;
SET ANSI_WARNINGS ON;
SET ARITHABORT ON;
SET CONCAT_NULL_YIELDS_NULL ON;
SET QUOTED_IDENTIFIER ON;
SET NUMERIC_ROUNDABORT OFF;
SET XACT_ABORT ON;

BEGIN TRANSACTION;

CREATE TABLE dbo.Users
(
    Id int IDENTITY(1, 1) NOT NULL,
    Username nvarchar(100) COLLATE Latin1_General_100_CI_AS NOT NULL,
    PasswordHash nvarchar(512) NOT NULL,
    [Role] varchar(10) COLLATE Latin1_General_100_BIN2 NOT NULL,
    PersonCode nvarchar(50) COLLATE Latin1_General_100_CI_AS NULL,
    FullName nvarchar(150) NULL,
    Gender nvarchar(20) NULL,
    CreatedAt datetime2(3) NOT NULL
        CONSTRAINT DF_Users_CreatedAt DEFAULT SYSUTCDATETIME(),

    CONSTRAINT PK_Users PRIMARY KEY (Id),
    CONSTRAINT UQ_Users_Username UNIQUE (Username),
    CONSTRAINT CK_Users_Username CHECK (LEN(LTRIM(RTRIM(Username))) > 0),
    CONSTRAINT CK_Users_PasswordHash CHECK (LEN(LTRIM(RTRIM(PasswordHash))) > 0),
    CONSTRAINT CK_Users_Role CHECK ([Role] IN ('Student', 'Teacher', 'Admin')),
    CONSTRAINT CK_Users_ProfileByRole CHECK
    (
        ([Role] = 'Admin' AND PersonCode IS NULL AND FullName IS NULL AND Gender IS NULL)
        OR
        (
            [Role] IN ('Student', 'Teacher')
            AND PersonCode IS NOT NULL AND LEN(LTRIM(RTRIM(PersonCode))) > 0
            AND FullName IS NOT NULL AND LEN(LTRIM(RTRIM(FullName))) > 0
            AND Gender IS NOT NULL AND LEN(LTRIM(RTRIM(Gender))) > 0
        )
    )
);

CREATE UNIQUE INDEX UX_Users_Role_PersonCode
    ON dbo.Users ([Role], PersonCode)
    WHERE PersonCode IS NOT NULL;

CREATE UNIQUE INDEX UX_Users_SingleAdmin
    ON dbo.Users ([Role])
    WHERE [Role] = 'Admin';

CREATE TABLE dbo.Questions
(
    Id int IDENTITY(1, 1) NOT NULL,
    OwnerTeacherId int NOT NULL,
    [Type] varchar(20) NOT NULL,
    [Text] nvarchar(max) NOT NULL,
    CreatedAt datetime2(3) NOT NULL
        CONSTRAINT DF_Questions_CreatedAt DEFAULT SYSUTCDATETIME(),

    CONSTRAINT PK_Questions PRIMARY KEY (Id),
    CONSTRAINT FK_Questions_Users FOREIGN KEY (OwnerTeacherId)
        REFERENCES dbo.Users (Id),
    CONSTRAINT CK_Questions_Type
        CHECK ([Type] IN ('MultipleChoice', 'MultipleSelect', 'TrueFalse')),
    CONSTRAINT CK_Questions_Text CHECK (LEN(LTRIM(RTRIM([Text]))) > 0)
);

CREATE TABLE dbo.QuestionOptions
(
    Id int IDENTITY(1, 1) NOT NULL,
    QuestionId int NOT NULL,
    [Text] nvarchar(max) NOT NULL,
    Position int NOT NULL,
    IsCorrect bit NOT NULL,

    CONSTRAINT PK_QuestionOptions PRIMARY KEY (Id),
    CONSTRAINT FK_QuestionOptions_Questions FOREIGN KEY (QuestionId)
        REFERENCES dbo.Questions (Id),
    CONSTRAINT UQ_QuestionOptions_QuestionId_Position UNIQUE (QuestionId, Position),
    CONSTRAINT CK_QuestionOptions_Position CHECK (Position >= 1),
    CONSTRAINT CK_QuestionOptions_Text CHECK (LEN(LTRIM(RTRIM([Text]))) > 0)
);

-- Validate the answer count in the API when saving a question and its options.
-- MultipleChoice and TrueFalse require exactly one correct option.
-- MultipleSelect requires at least two correct options.

CREATE TABLE dbo.Quizzes
(
    Id int IDENTITY(1, 1) NOT NULL,
    OwnerTeacherId int NOT NULL,
    Title nvarchar(250) NOT NULL,
    [Status] varchar(20) NOT NULL
        CONSTRAINT DF_Quizzes_Status DEFAULT 'Draft',
    CreatedAt datetime2(3) NOT NULL
        CONSTRAINT DF_Quizzes_CreatedAt DEFAULT SYSUTCDATETIME(),
    UpdatedAt datetime2(3) NOT NULL
        CONSTRAINT DF_Quizzes_UpdatedAt DEFAULT SYSUTCDATETIME(),

    CONSTRAINT PK_Quizzes PRIMARY KEY (Id),
    CONSTRAINT FK_Quizzes_Users FOREIGN KEY (OwnerTeacherId)
        REFERENCES dbo.Users (Id),
    CONSTRAINT CK_Quizzes_Title CHECK (LEN(LTRIM(RTRIM(Title))) > 0),
    CONSTRAINT CK_Quizzes_Status CHECK ([Status] = 'Draft')
);

CREATE TABLE dbo.QuizQuestions
(
    QuizId int NOT NULL,
    QuestionId int NOT NULL,
    Position int NOT NULL,

    CONSTRAINT PK_QuizQuestions PRIMARY KEY (QuizId, QuestionId),
    CONSTRAINT FK_QuizQuestions_Quizzes FOREIGN KEY (QuizId)
        REFERENCES dbo.Quizzes (Id),
    CONSTRAINT FK_QuizQuestions_Questions FOREIGN KEY (QuestionId)
        REFERENCES dbo.Questions (Id),
    CONSTRAINT UQ_QuizQuestions_QuizId_Position UNIQUE (QuizId, Position),
    CONSTRAINT CK_QuizQuestions_Position CHECK (Position >= 1)
);

COMMIT TRANSACTION;
GO
