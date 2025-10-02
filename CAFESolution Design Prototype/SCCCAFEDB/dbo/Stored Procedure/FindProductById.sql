CREATE PROCEDURE [dbo].[FindProductById]
	 @productId INT

AS
	BEGIN
SET NOCOUNT ON;
 
SELECT *
FROM [dbo].[Products] AS SCCCAFE 
WHERE [SCCCAFE].[productId] =@productId;

END