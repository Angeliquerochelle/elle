CREATE TABLE [dbo].[Products]
(
	[productId] INT NOT NULL PRIMARY KEY, 
    [productName] VARCHAR(50) NULL,
    [productType] VARCHAR(50) NULL,
    [productUnit] VARCHAR(50) NULL, 
    [productStocks] INT NULL, 
    [productPrice] DECIMAL NULL, 
    
)
