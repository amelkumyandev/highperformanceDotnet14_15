USE master;
GO
IF DB_ID(N'HpNetChapter18') IS NULL
    CREATE DATABASE HpNetChapter18;
GO
ALTER DATABASE HpNetChapter18 SET COMPATIBILITY_LEVEL = 170;
ALTER DATABASE HpNetChapter18 SET RECOVERY SIMPLE;
ALTER DATABASE HpNetChapter18 SET DELAYED_DURABILITY = DISABLED;
GO
USE HpNetChapter18;
GO
SET NOCOUNT ON;
SET XACT_ABORT ON;
IF OBJECT_ID(N'dbo.FixtureVersion', N'U') IS NULL
BEGIN
    BEGIN TRANSACTION;

    CREATE TABLE dbo.Parts
    (
        Id int NOT NULL CONSTRAINT PK_Parts PRIMARY KEY,
        PriceCents int NOT NULL,
        Description nvarchar(224) NOT NULL
    );
    CREATE TABLE dbo.Orders
    (
        Id int NOT NULL CONSTRAINT PK_Orders PRIMARY KEY,
        CustomerId int NOT NULL,
        Note nvarchar(320) NOT NULL
    );
    CREATE TABLE dbo.OrderLines
    (
        Id int NOT NULL CONSTRAINT PK_OrderLines PRIMARY KEY,
        OrderId int NOT NULL CONSTRAINT FK_OrderLines_Orders REFERENCES dbo.Orders(Id),
        Units int NOT NULL,
        Note nvarchar(224) NOT NULL
    );
    CREATE INDEX IX_OrderLines_OrderId ON dbo.OrderLines(OrderId) INCLUDE (Units);
    CREATE TABLE dbo.PostedReadings
    (
        RunId uniqueidentifier NOT NULL,
        BatchNo int NOT NULL,
        RowNo int NOT NULL,
        Reading int NOT NULL,
        CONSTRAINT PK_PostedReadings PRIMARY KEY (RunId, BatchNo, RowNo)
    );

    INSERT dbo.Parts (Id, PriceCents, Description)
        SELECT CONVERT(int, value), 31 + (CONVERT(int, value) * 9) % 7500, REPLICATE(N'P', 224)
        FROM GENERATE_SERIES(1, 16384);

    INSERT dbo.Orders (Id, CustomerId, Note)
        SELECT CONVERT(int, value), 1 + CONVERT(int, value) % 71, REPLICATE(N'O', 320)
        FROM GENERATE_SERIES(1, 2048);

    INSERT dbo.OrderLines (Id, OrderId, Units, Note)
        SELECT (o.Id - 1) * 6 + s.value, o.Id, 1 + (o.Id * 17 + s.value * 5) % 23,
               REPLICATE(N'L', 224)
        FROM dbo.Orders AS o
        CROSS JOIN GENERATE_SERIES(1, 6) AS s;

    CREATE TABLE dbo.FixtureVersion (VersionNumber int NOT NULL PRIMARY KEY);
    INSERT dbo.FixtureVersion (VersionNumber) VALUES (1);

    COMMIT;
    UPDATE STATISTICS dbo.Parts WITH FULLSCAN;
    UPDATE STATISTICS dbo.Orders WITH FULLSCAN;
    UPDATE STATISTICS dbo.OrderLines WITH FULLSCAN;
END;
GO
