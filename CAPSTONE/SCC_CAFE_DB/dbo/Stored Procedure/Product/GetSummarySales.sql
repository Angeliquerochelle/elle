CREATE PROCEDURE [dbo].[GetSummarySales]
AS
BEGIN
    SELECT 
        MOP.MOPName AS PaymentType, 
        SUM(S.TotalAmount) AS TotalAmount,
        (SELECT SUM(TotalAmount) FROM [dbo].[Sales]) AS OverallTotal
    FROM 
        [dbo].[ModeOfPaymentLists] MOP
    LEFT JOIN 
        [dbo].[Sales] S ON MOP.MOPName = S.PaymentType
    GROUP BY 
        MOP.MOPName;
END;
