CREATE PROCEDURE [dbo].[UpdateProduct]
    @ProductId INT,
    @Quantity INT,
    @Price DECIMAL(10, 2),
    @Expenses DECIMAL(10, 2)
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE [dbo].[Products]
    SET 
        Quantity = @Quantity,   
        Price = @Price,
        Expenses = @Expenses
    WHERE [Id] = @ProductId;
END;
