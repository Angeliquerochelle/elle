CREATE PROCEDURE [dbo].[UploadProduct]
    @productId INT,
    @productName NVARCHAR(50),
    @productType NVARCHAR(50),
    @productUnit NVARCHAR(50), 
    @productStocks INT, 
    @productPrice DECIMAL 
AS
BEGIN
    INSERT INTO [dbo].[Products] (productId, productName, productType, productUnit, productStocks, productPrice)
    VALUES (@productId, @productName, @productType, @productUnit, @productStocks, @productPrice);
END;
