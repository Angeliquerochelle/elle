CREATE PROCEDURE [dbo].[CheckProductExpiration]
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO [dbo].[ExpiredProducts] (
        [Name], [Type], [Unit], [Quantity], [UnitValue], [Price], 
        [Expenses], [SoldProducts], [Month], [CreatedDate], 
        [BatchCode], [DateAndTime], [ExpirationDate], [AlcoholPercentage]
    )
    SELECT 
        [Name], [Type], [Unit], [Quantity], [UnitValue], [Price],
        [Expenses], [SoldProducts], FORMAT([CreatedDate], 'MMMM yyyy'), 
        [CreatedDate], [BatchCode], [DateAndTime], [ExpirationDate], [AlcoholPercentage]
    FROM [dbo].[Products]
    WHERE [ExpirationDate] < GETDATE() AND [ExpirationDate] IS NOT NULL;

    DELETE FROM [dbo].[Products]
    WHERE [ExpirationDate] < GETDATE() AND [ExpirationDate] IS NOT NULL;

END;
