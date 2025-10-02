CREATE PROCEDURE [dbo].[AddProduct]
    @ProductName VARCHAR(50),
    @ProductType VARCHAR(50),
    @BatchCode VARCHAR(150),
    @Quantity INT,
    @Unit VARCHAR(50),
    @UnitValue VARCHAR(20),
    @Price DECIMAL(10, 2),
    @ExpensesType VARCHAR(50),
    @Expenses DECIMAL(10, 2),
    @SoldProducts int,
    @CreatedDate DATETIME, 
    @ExpirationDate DATETIME,
    @AlcoholPercentage VARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM [dbo].[ProductTypeList] WHERE [Name] = @ProductType)
    BEGIN
        INSERT INTO [dbo].[ProductTypeList] ([Name]) VALUES (@ProductType);
    END

    DECLARE @ProductTypeId INT;
    SELECT @ProductTypeId = Id FROM [dbo].[ProductTypeList] WHERE [Name] = @ProductType;

    IF NOT EXISTS (SELECT 1 FROM [dbo].[ProductNameList] WHERE [Name] = @ProductName AND TypeId = @ProductTypeId)
    BEGIN
        INSERT INTO [dbo].[ProductNameList] ([Name], [TypeId]) VALUES (@ProductName, @ProductTypeId);
    END

    IF NOT EXISTS (SELECT 1 FROM [dbo].[ProductUnitList] WHERE [Name] = @Unit)
    BEGIN
        INSERT INTO [dbo].[ProductUnitList] ([Name]) VALUES (@Unit);
    END

    INSERT INTO [dbo].[Products] ([Name], [Type], BatchCode, [Unit], [Quantity], [UnitValue], [Price], [Expenses], [ExpensesTyoe],[SoldProducts], [CreatedDate], [ExpirationDate], [AlcoholPercentage])
    VALUES (@ProductName, @ProductType, @BatchCode, @Unit, @Quantity, @UnitValue, @Price, @Expenses, @ExpensesType ,@SoldProducts, @CreatedDate, @ExpirationDate, @AlcoholPercentage);
END;
