-- PersonDirectory reference schema for SQL Server.
-- The running application currently uses EF Core InMemory, not this script.
-- This file is kept as a manual SQL mirror of the current EF Core model.

IF DB_ID(N'PersonDirectory') IS NULL
BEGIN
    CREATE DATABASE PersonDirectory;
END
GO

USE PersonDirectory;
GO

IF OBJECT_ID(N'dbo.City', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.City
    (
        Id        INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_City PRIMARY KEY,
        Name      NVARCHAR(100) NOT NULL,
        CreatedAt DATETIME2 NOT NULL CONSTRAINT DF_City_CreatedAt DEFAULT SYSUTCDATETIME(),
        UpdatedAt DATETIME2 NULL
    );
END
GO

IF OBJECT_ID(N'dbo.Person', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Person
    (
        Id             INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Person PRIMARY KEY,
        FirstName      NVARCHAR(50) NOT NULL,
        LastName       NVARCHAR(50) NOT NULL,
        Gender         INT NOT NULL,
        PersonalNumber NVARCHAR(11) NOT NULL,
        BirthDate      DATE NOT NULL,
        CityId         INT NOT NULL,
        ImagePath      NVARCHAR(500) NULL,
        CreatedAt      DATETIME2 NOT NULL CONSTRAINT DF_Person_CreatedAt DEFAULT SYSUTCDATETIME(),
        UpdatedAt      DATETIME2 NULL,

        CONSTRAINT FK_Person_City_CityId
            FOREIGN KEY (CityId) REFERENCES dbo.City(Id)
    );

    CREATE UNIQUE INDEX IX_Person_PersonalNumber
        ON dbo.Person(PersonalNumber);
END
GO

IF OBJECT_ID(N'dbo.PhoneNumber', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.PhoneNumber
    (
        Id        INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_PhoneNumber PRIMARY KEY,
        Type      INT NOT NULL,
        Number    NVARCHAR(50) NOT NULL,
        PersonId  INT NOT NULL,
        CreatedAt DATETIME2 NOT NULL CONSTRAINT DF_PhoneNumber_CreatedAt DEFAULT SYSUTCDATETIME(),
        UpdatedAt DATETIME2 NULL,

        CONSTRAINT FK_PhoneNumber_Person_PersonId
            FOREIGN KEY (PersonId) REFERENCES dbo.Person(Id) ON DELETE CASCADE
    );
END
GO

IF OBJECT_ID(N'dbo.PersonRelation', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.PersonRelation
    (
        Id              INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_PersonRelation PRIMARY KEY,
        PersonId        INT NOT NULL,
        RelatedPersonId INT NOT NULL,
        Type            INT NOT NULL,
        CreatedAt       DATETIME2 NOT NULL CONSTRAINT DF_PersonRelation_CreatedAt DEFAULT SYSUTCDATETIME(),
        UpdatedAt       DATETIME2 NULL,

        CONSTRAINT FK_PersonRelation_Person_PersonId
            FOREIGN KEY (PersonId) REFERENCES dbo.Person(Id) ON DELETE CASCADE,
        CONSTRAINT FK_PersonRelation_Person_RelatedPersonId
            FOREIGN KEY (RelatedPersonId) REFERENCES dbo.Person(Id)
    );

    CREATE UNIQUE INDEX IX_PersonRelation_PersonId_RelatedPersonId_Type
        ON dbo.PersonRelation(PersonId, RelatedPersonId, Type);
END
GO

IF NOT EXISTS (SELECT 1 FROM dbo.City)
BEGIN
    INSERT INTO dbo.City (Name)
    VALUES
        (N'Tbilisi'),
        (N'Abasha'),
        (N'Ambrolauri'),
        (N'Akhalkalaki'),
        (N'Akhaltsikhe'),
        (N'Akhmeta'),
        (N'Batumi'),
        (N'Baghdati'),
        (N'Bolnisi'),
        (N'Borjomi'),
        (N'Gardabani'),
        (N'Gori'),
        (N'Gurjaani'),
        (N'Dedoplistskaro'),
        (N'Dmanisi'),
        (N'Dusheti'),
        (N'Vale'),
        (N'Vani'),
        (N'Zestaponi'),
        (N'Zugdidi'),
        (N'Tetritskaro'),
        (N'Telavi'),
        (N'Terjola'),
        (N'Kaspi'),
        (N'Lagodekhi'),
        (N'Lanchkhuti'),
        (N'Marneuli'),
        (N'Martvili'),
        (N'Mtskheta'),
        (N'Ninotsminda'),
        (N'Ozurgeti'),
        (N'Oni'),
        (N'Rustavi'),
        (N'Sagarejo'),
        (N'Samtredia'),
        (N'Sachkhere'),
        (N'Senaki'),
        (N'Sighnaghi'),
        (N'Tkibuli'),
        (N'Poti'),
        (N'Kareli'),
        (N'Kobuleti'),
        (N'Kutaisi'),
        (N'Kvareli'),
        (N'Tsageri'),
        (N'Tsalenjikha'),
        (N'Tsalka'),
        (N'Tsnori'),
        (N'Tskaltubo'),
        (N'Chiatura'),
        (N'Khashuri'),
        (N'Khobi'),
        (N'Khoni'),
        (N'Jvari');
END
GO
