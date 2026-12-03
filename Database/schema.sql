-- Rizzort database for Microsoft SQL Server (SQL Server Express).
-- The app runs this automatically on first start. You can also run it yourself
-- in SQL Server Management Studio (SSMS): connect, open this file, press Execute.
-- Default account is created by the app: admin / admin123 (stored as a salted hash).

IF DB_ID(N'RizzortDB') IS NULL
    CREATE DATABASE RizzortDB;
GO

USE RizzortDB;
GO

IF OBJECT_ID(N'dbo.Users', N'U') IS NULL
CREATE TABLE dbo.Users (
    Id           INT IDENTITY(1,1) PRIMARY KEY,
    Username     NVARCHAR(50)  NOT NULL UNIQUE,
    FullName     NVARCHAR(100) NOT NULL,
    PasswordHash NVARCHAR(200) NOT NULL,
    Salt         NVARCHAR(100) NOT NULL,
    Role         NVARCHAR(30)  NOT NULL DEFAULT 'Staff'
);

IF OBJECT_ID(N'dbo.Bookings', N'U') IS NULL
CREATE TABLE dbo.Bookings (
    Id            INT IDENTITY(1,1) PRIMARY KEY,
    Reference     NVARCHAR(30)  NOT NULL UNIQUE,
    GuestName     NVARCHAR(100) NOT NULL,
    Email         NVARCHAR(150) NOT NULL,
    Mobile        NVARCHAR(30)  NOT NULL,
    PackageName   NVARCHAR(50)  NOT NULL,
    CottageName   NVARCHAR(50)  NOT NULL,
    Guests        INT           NOT NULL,
    VisitDate     DATE          NOT NULL,
    PackageFee    DECIMAL(10,2) NOT NULL,
    CottageFee    DECIMAL(10,2) NOT NULL,
    Total         DECIMAL(10,2) NOT NULL,
    PaymentMethod NVARCHAR(10)  NOT NULL,
    CreatedAt     DATETIME2     NOT NULL,
    CreatedBy     NVARCHAR(50)  NOT NULL
);

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Bookings_VisitDate' AND object_id = OBJECT_ID(N'dbo.Bookings'))
CREATE INDEX IX_Bookings_VisitDate ON dbo.Bookings (VisitDate);
GO

-- Handy queries to show during the defense:
-- SELECT * FROM dbo.Bookings ORDER BY VisitDate DESC;
-- SELECT Id, Username, FullName, Role FROM dbo.Users;
