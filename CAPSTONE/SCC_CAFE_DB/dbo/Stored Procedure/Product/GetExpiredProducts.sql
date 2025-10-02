CREATE PROCEDURE [dbo].[GetExpiredProducts]
	AS
BEGIN
    SET NOCOUNT ON;

    SELECT 
        [Id] AS ProductId, 
        [Name] AS ProductName, 
        [Type] AS ProductType, 
        [BatchCode], 
        [Unit], 
        [Quantity], 
        [UnitValue], 
        [Price],
        [Expenses],
        [CreatedDate],
        [ExpirationDate],
        [AlcoholPercentage],
        [SoldProducts], 
        FORMAT(CreatedDate, 'MMMM yyyy') AS Month
    FROM [dbo].[ExpiredProducts];
END;