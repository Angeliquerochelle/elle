CREATE PROCEDURE [dbo].[UpdateProduct]
	@productId INT,
    @productName NVARCHAR(50),
    @productType NVARCHAR(50),
    @productUnit NVARCHAR(50),
    @productStocks Int,
    @productPrice DECIMAL
   
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE [dbo].[Products]
    SET
        productName = @productName,
        productType = @productType,
        productUnit= @productUnit,
        productStocks = @productStocks,
        productPrice = @productPrice
    WHERE productId = @productId;
END;
