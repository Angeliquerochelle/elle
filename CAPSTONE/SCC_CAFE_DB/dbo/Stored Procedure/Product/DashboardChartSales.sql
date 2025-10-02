CREATE PROCEDURE [dbo].[DashboardChartSales]
	@ToDate DATE
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @MaxSaleDate DATE = ISNULL(@ToDate, GETDATE());
    DECLARE @Month1StartDate DATE = DATEFROMPARTS(YEAR(@MaxSaleDate), MONTH(@MaxSaleDate), 1);
    DECLARE @Month2StartDate DATE = DATEADD(MONTH, -1, @Month1StartDate);
    DECLARE @Month3StartDate DATE = DATEADD(MONTH, -2, @Month1StartDate);
    DECLARE @Month4StartDate DATE = DATEADD(MONTH, -3, @Month1StartDate);

    SELECT 
        ProductType,

        COALESCE(SUM(CASE WHEN SaleDate >= @Month1StartDate AND SaleDate < DATEADD(MONTH, 1, @Month1StartDate) THEN TotalAmount ELSE 0 END), 0) AS Month1Sales,
        COALESCE(SUM(CASE WHEN SaleDate >= @Month2StartDate AND SaleDate < DATEADD(MONTH, 1, @Month2StartDate) THEN TotalAmount ELSE 0 END), 0) AS Month2Sales,
        COALESCE(SUM(CASE WHEN SaleDate >= @Month3StartDate AND SaleDate < DATEADD(MONTH, 1, @Month3StartDate) THEN TotalAmount ELSE 0 END), 0) AS Month3Sales,
        COALESCE(SUM(CASE WHEN SaleDate >= @Month4StartDate AND SaleDate < DATEADD(MONTH, 1, @Month4StartDate) THEN TotalAmount ELSE 0 END), 0) AS Month4Sales
        
    FROM 
        Sales
    GROUP BY ProductType;
END;