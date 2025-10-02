CREATE TABLE [dbo].[Sales]
(
	SaleId INT PRIMARY KEY IDENTITY(1,1),
    OrderNumber INT,
    CustomerName NVARCHAR(100),
    Unit NVARCHAR(50),
    UnitValue VARCHAR(50),
    Quantity INT,
    PaymentType NVARCHAR(50),
    SaleDate DATE,
    TotalAmount DECIMAL(10,2),
    ProductType NVARCHAR(50), 
    [ProductName] NVARCHAR(50) NULL, 
    ProductExpenses DECIMAL(18, 2) NULL, 
    [BatchCode] VARCHAR(MAX) NULL
)
