CREATE PROCEDURE [dbo].[FindProductById]
    @ProductId INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT 
        [Id] as ProductId, 
        [Name] as ProductName, 
        [Type] as ProductType, 
        [BatchCode], 
        [Unit], 
        [Quantity], 
        [UnitValue], 
        [Price],
        [Expenses],
        [CreatedDate],
        [ExpirationDate],
        [SoldProducts]
    FROM [dbo].[Products]
    WHERE Id = @ProductId;
END;
