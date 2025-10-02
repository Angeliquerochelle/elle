CREATE TABLE [dbo].[Products]
(
	Id INT IDENTITY(1,1) PRIMARY KEY,
    [Name] VARCHAR(50) NULL,
    [Type] VARCHAR(50) NULL,
    [Unit] VARCHAR(50) NULL,
    Quantity INT NOT NULL,
    UnitValue VARCHAR(20),
    Price DECIMAL(10, 2) NOT NULL, 
    [Expenses] DECIMAL(18, 2) NULL, 
    [SoldProducts] INT, 
    [Month] DATETIME NULL, 
    [CreatedDate] DATETIME NULL, 
    [BatchCode] VARCHAR(MAX) NULL, 
    [DateAndTime] DATETIME NULL, 
    [ExpirationDate] DATETIME NULL, 
    [AlcoholPercentage] VARCHAR(50) NULL, 
    [ExpensesTyoe] VARCHAR(50) NULL, 
    
)
