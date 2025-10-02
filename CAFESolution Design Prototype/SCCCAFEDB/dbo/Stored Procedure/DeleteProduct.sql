CREATE PROCEDURE [dbo].[DeleteProduct]
	@productId INT
AS
BEGIN
    SET NOCOUNT ON;

    DELETE FROM [dbo].[Products]
    WHERE productId = @productId;
END;