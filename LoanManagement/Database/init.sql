IF DB_ID('LoanManagementDb') IS NULL
BEGIN
    CREATE DATABASE LoanManagementDb;
END
GO

USE LoanManagementDb;
GO

IF OBJECT_ID('dbo.LoanApplications', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.LoanApplications
    (
        Id INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        CustomerName NVARCHAR(150) NOT NULL,
        NicPassportNumber NVARCHAR(30) NOT NULL,
        LoanType NVARCHAR(20) NOT NULL,
        InterestRate DECIMAL(5,2) NOT NULL,
        LoanAmount DECIMAL(18,2) NOT NULL,
        DurationMonths INT NOT NULL,
        Status NVARCHAR(20) NOT NULL,
        CreatedAt DATETIME2 NOT NULL CONSTRAINT DF_LoanApplications_CreatedAt DEFAULT SYSUTCDATETIME()
    );
END
GO

IF NOT EXISTS
(
    SELECT 1
    FROM sys.indexes
    WHERE name = 'UX_LoanApplications_NicPassportNumber_LoanType'
      AND object_id = OBJECT_ID('dbo.LoanApplications')
)
BEGIN
    CREATE UNIQUE INDEX UX_LoanApplications_NicPassportNumber_LoanType
        ON dbo.LoanApplications (NicPassportNumber, LoanType);
END
GO

IF OBJECT_ID('dbo.CustomerDetails', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.CustomerDetails
    (
        Id INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        LoanApplicationId INT NOT NULL,
        CustomerName NVARCHAR(150) NOT NULL,
        NicPassportNumber NVARCHAR(30) NOT NULL,
        CreatedAt DATETIME2 NOT NULL,
        CONSTRAINT FK_CustomerDetails_LoanApplications
            FOREIGN KEY (LoanApplicationId) REFERENCES dbo.LoanApplications(Id),
        CONSTRAINT UQ_CustomerDetails_LoanApplicationId UNIQUE (LoanApplicationId)
    );
END
GO
