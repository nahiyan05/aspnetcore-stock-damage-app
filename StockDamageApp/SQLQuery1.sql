-- ===== 1) Create DB =====
IF DB_ID('StockDamageDB') IS NULL
    CREATE DATABASE StockDamageDB;
GO
USE StockDamageDB;
GO

-- ===== 2) Drop old objects (safe re-run) =====
IF OBJECT_ID('dbo.SP_StockDamage_Save','P') IS NOT NULL DROP PROCEDURE dbo.SP_StockDamage_Save;
IF OBJECT_ID('dbo.StockDamage','U') IS NOT NULL DROP TABLE dbo.StockDamage;
IF OBJECT_ID('dbo.Employee','U') IS NOT NULL DROP TABLE dbo.Employee;
IF OBJECT_ID('dbo.Currency','U') IS NOT NULL DROP TABLE dbo.Currency;
IF OBJECT_ID('dbo.Stock','U') IS NOT NULL DROP TABLE dbo.Stock;
IF OBJECT_ID('dbo.SubItemCode','U') IS NOT NULL DROP TABLE dbo.SubItemCode;
IF OBJECT_ID('dbo.Godown','U') IS NOT NULL DROP TABLE dbo.Godown;
GO

-- ===== 3) Tables + sample data =====

CREATE TABLE dbo.Godown(
    AutoSlNo INT IDENTITY(1,1) PRIMARY KEY,
    GodownNo VARCHAR(20) NOT NULL,
    GodownName VARCHAR(100) NOT NULL
);
INSERT INTO dbo.Godown(GodownNo, GodownName)
VALUES ('G001','Main Warehouse'), ('G002','Secondary Warehouse');

CREATE TABLE dbo.SubItemCode(
    AutoSlNo INT IDENTITY(1,1) PRIMARY KEY,
    SubItemCode VARCHAR(50) NOT NULL,
    SubItemName VARCHAR(150) NOT NULL,
    Unit VARCHAR(20) NOT NULL,
    Weight DECIMAL(10,2) NULL
);
INSERT INTO dbo.SubItemCode(SubItemCode, SubItemName, Unit, Weight)
VALUES ('ITM-001','Steel Bolt','PCS',0.05),
       ('ITM-002','Lubricant Oil','LTR',1.00);

CREATE TABLE dbo.Stock(
    StockId INT IDENTITY(1,1) PRIMARY KEY,
    SubItemCode VARCHAR(50) NOT NULL,
    StockQty DECIMAL(18,2) NOT NULL
);
INSERT INTO dbo.Stock(SubItemCode, StockQty)
VALUES ('ITM-001',500), ('ITM-002',120);

CREATE TABLE dbo.Currency(
    CurrencyId INT IDENTITY(1,1) PRIMARY KEY,
    CurrencyName VARCHAR(50) NOT NULL,
    ConversionRate DECIMAL(18,4) NOT NULL
);
INSERT INTO dbo.Currency(CurrencyName, ConversionRate)
VALUES ('BDT',1.0000), ('USD',110.0000);

CREATE TABLE dbo.Employee(
    EmployeeId INT IDENTITY(1,1) PRIMARY KEY,
    EmployeeName VARCHAR(100) NOT NULL
);
INSERT INTO dbo.Employee(EmployeeName)
VALUES ('Rahim'), ('Karim');

CREATE TABLE dbo.StockDamage(
    DamageId INT IDENTITY(1,1) PRIMARY KEY,
    VoucherNo VARCHAR(50) NOT NULL,
    GodownName VARCHAR(100) NOT NULL,
    SubItemCode VARCHAR(50) NOT NULL,
    BatchNo VARCHAR(20) NOT NULL,
    Currency VARCHAR(20) NOT NULL,
    Quantity DECIMAL(18,2) NOT NULL,
    Rate DECIMAL(18,2) NOT NULL,
    AmountBDT DECIMAL(18,2) NOT NULL,
    ExchangeRate DECIMAL(18,4) NOT NULL,
    TotalAmount DECIMAL(18,2) NOT NULL,
    DrACHead VARCHAR(100) NOT NULL,
    EmployeeName VARCHAR(100) NOT NULL,
    Comments VARCHAR(250) NULL,
    EntryDate DATETIME NOT NULL DEFAULT GETDATE()
);
GO

-- ===== 4) Stored procedure (Save must use this) =====
CREATE PROCEDURE dbo.SP_StockDamage_Save
(
    @VoucherNo VARCHAR(50),
    @GodownName VARCHAR(100),
    @SubItemCode VARCHAR(50),
    @BatchNo VARCHAR(20),
    @Currency VARCHAR(20),
    @Quantity DECIMAL(18,2),
    @Rate DECIMAL(18,2),
    @AmountBDT DECIMAL(18,2),
    @ExchangeRate DECIMAL(18,4),
    @TotalAmount DECIMAL(18,2),
    @DrACHead VARCHAR(100),
    @EmployeeName VARCHAR(100),
    @Comments VARCHAR(250)
)
AS
BEGIN
    INSERT INTO dbo.StockDamage
    (
        VoucherNo, GodownName, SubItemCode, BatchNo, Currency,
        Quantity, Rate, AmountBDT, ExchangeRate, TotalAmount,
        DrACHead, EmployeeName, Comments
    )
    VALUES
    (
        @VoucherNo, @GodownName, @SubItemCode, @BatchNo, @Currency,
        @Quantity, @Rate, @AmountBDT, @ExchangeRate, @TotalAmount,
        @DrACHead, @EmployeeName, @Comments
    );
END
GO
