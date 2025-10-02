EXEC dbo.FinancialCalculations 
    @FromDate = '2025-01-01', 
    @ToDate = '2025-01-10', 
    @PaymentType = 'All', 
    @ProductType = 'All', 
    @ProductName = 'All', 
    @BatchCode = 'All', 
    @ProductUnitValue = 'All', 
    @ProductUnit = 'All';