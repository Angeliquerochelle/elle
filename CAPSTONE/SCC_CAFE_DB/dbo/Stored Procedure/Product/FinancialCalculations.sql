CREATE PROCEDURE [dbo].[FinancialCalculations]
    @FromDate DATE,
    @ToDate DATE,
    @PaymentType VARCHAR(50),
    @ProductType VARCHAR(50),
    @ProductName VARCHAR(50),
    @BatchCode VARCHAR(50),
    @ProductUnitValue VARCHAR(50),
    @ProductUnit VARCHAR(50)
AS
BEGIN
    SELECT 
        SUM(s.ProductExpenses) AS TotalProductExpenses,
        SUM(s.TotalAmount) AS TotalAmount,
        SUM(s.TotalAmount) - SUM(s.ProductExpenses) AS TotalNetAmount
    FROM 
        [dbo].[Sales] s
    WHERE
          s.SaleDate BETWEEN @FromDate AND @ToDate
            AND (@PaymentType = 'All' OR s.PaymentType = @PaymentType)
            AND (@ProductType = 'All' OR s.ProductType = @ProductType)
            AND (@ProductName = 'All' OR s.ProductName = @ProductName)
            AND (@BatchCode = 'All' OR s.BatchCode = @BatchCode)
            AND (
                @ProductUnitValue = 'All' 
                OR @ProductUnitValue IS NULL
                OR CHARINDEX(@ProductUnitValue, s.UnitValue) > 0
            )
            AND (
                @ProductUnit = 'All' 
                OR @ProductUnit IS NULL
                OR CHARINDEX(@ProductUnit, s.Unit) > 0
            )
END;
