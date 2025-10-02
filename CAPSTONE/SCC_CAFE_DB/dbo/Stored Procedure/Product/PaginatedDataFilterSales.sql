CREATE PROCEDURE [dbo].[PaginatedDataFilterSales]
	 @FromDate DATE,
    @ToDate DATE,
    @PaymentType VARCHAR(50),
    @ProductType VARCHAR(50),
    @ProductName VARCHAR(50),
    @BatchCode VARCHAR(50),
    @ProductUnitValue VARCHAR(50),
    @ProductUnit VARCHAR(50),
    @FinancialType VARCHAR(50),
    @PageNumber INT,
    @PageSize INT,
    @CustomerName VARCHAR(100) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    IF @FromDate IS NULL OR @ToDate IS NULL
    BEGIN
        SET @FromDate = DATEADD(MONTH, -3, GETDATE());
        SET @ToDate = GETDATE();
    END;

    BEGIN
        SELECT 
            s.CustomerName,
            s.OrderNumber,
            s.ProductName,
            s.ProductType,
            s.BatchCode,
            s.UnitValue + ' ' + s.Unit AS UnitNameAndValue,
            s.Quantity,
            s.PaymentType,
            s.SaleDate,
            s.ProductExpenses,
            (s.TotalAmount - s.ProductExpenses) AS Net,
            s.TotalAmount
        FROM 
            Sales s
        WHERE 
             s.SaleDate BETWEEN @FromDate AND @ToDate
            AND (@PaymentType = 'All' OR s.PaymentType = @PaymentType)
            AND (@ProductType = 'All' OR s.ProductType = @ProductType)
            AND (@ProductName = 'All' OR s.ProductName = @ProductName)
            AND (@BatchCode = 'All' OR s.BatchCode COLLATE SQL_Latin1_General_CP1_CI_AS = @BatchCode COLLATE SQL_Latin1_General_CP1_CI_AS)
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
            AND (@CustomerName IS NULL OR s.CustomerName LIKE '%' + @CustomerName + '%')
        ORDER BY 
            s.SaleDate
        OFFSET (@PageNumber - 1) * @PageSize ROWS
        FETCH NEXT @PageSize ROWS ONLY;
    END;
END;
