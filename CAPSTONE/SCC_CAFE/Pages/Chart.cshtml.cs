#nullable disable
using Dapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;
using SCC_CAFE.Classes;
using SCC_CAFE.Pages;
using SCC_CAFE.Services;
using System.Data;
using static SCC_CAFE.Pages.SalesModel;

namespace SCC_CAFE.Pages
{
    [Authorize]
    public class ChartModel : PageModel
    {
        private readonly SqlConnection _connection;
        public SaleDataSelectedValue _selectedParameter;
        public List<SaleData> Sales2 {  get; set; }
        public Dictionary<string, SaleData> GroupedSales { get; set; } = new();
        public List<(string Name, DateTime StartDate, DateTime EndDate)> LastMonths { get; set; } = new();
        public Dictionary<string, string> ProductColors { get; set; } = new();
        public decimal TotalIncome { get; set; } = 0;
        public ChartModel (IConfiguration config, SaleDataSelectedValue _parameter)
        {
            _selectedParameter = _parameter;
            _connection = new SqlConnection(config.GetConnectionString("SCCCAFE"));

        }
        private List<(string Name, DateTime StartDate, DateTime EndDate)> GenerateMonths(DateTime fromDate, DateTime toDate)
        {
            var months = new List<(string, DateTime, DateTime)>();
            var current = new DateTime(fromDate.Year, fromDate.Month, 1);

            while (current <= toDate)
            {
                var startDate = current;
                var endDate = current.AddMonths(1);
                months.Add((current.ToString("MMMM yyyy"), startDate, endDate));
                current = endDate;
            }

            return months;
        }
        public async Task OnGetAsync()
        {
           await GetSalesChartAsync();
        }
        public string GetRandomColor()
        {
            var rand = new Random();
            return $"#{rand.Next(0x1000000):X6}";
        }

        public async Task CalculateTotalIncomeAsync()
        {

            var result = await _connection.QueryFirstOrDefaultAsync<TotalIncomeData>(
                "EXEC [dbo].[FinancialCalculations] @FromDate, @ToDate, @PaymentType, @ProductType, @ProductName, @BatchCode, @ProductUnitValue, @ProductUnit",
                new
                {
                    FromDate = _selectedParameter.FromDate,
                    ToDate = _selectedParameter.ToDate,
                    PaymentType = _selectedParameter.PaymentType,
                    ProductType = _selectedParameter.ProductType,
                    ProductName = _selectedParameter.ProductName,
                    BatchCode = _selectedParameter.BatchCode,
                    ProductUnitValue = _selectedParameter.UnitValue,
                    ProductUnit = _selectedParameter.Unit
                });

            if (result != null)
            {
                decimal totalProductExpenses = result.TotalProductExpenses;
                decimal totalAmount = result.TotalAmount;
                decimal totalNetAmount = result.TotalNetAmount;

                if (_selectedParameter.FinancialType == "Expenses")
                {
                    TotalIncome = totalProductExpenses;
                }
                else if (_selectedParameter.FinancialType == "Net")
                {
                    TotalIncome = totalNetAmount;
                }
                else if (_selectedParameter.FinancialType == "Gross")
                {
                    TotalIncome = totalAmount;
                }
            }
            else
            {
                TotalIncome = 0;
            }
        }



        public async Task<List<SaleData>> GetSalesChartAsync()
        {
            if (_selectedParameter != null)
            {
                var storedProcedure = "[dbo].[FilterChartSales]";
                var parameters = new DynamicParameters();
                parameters.Add("@FromDate", _selectedParameter.FromDate, DbType.Date, ParameterDirection.Input);
                parameters.Add("@ToDate", _selectedParameter.ToDate, DbType.Date, ParameterDirection.Input);
                parameters.Add("@PaymentType", _selectedParameter.PaymentType ?? "All", DbType.String, ParameterDirection.Input);
                parameters.Add("@ProductType", _selectedParameter.ProductType ?? "All", DbType.String, ParameterDirection.Input);
                parameters.Add("@ProductName", _selectedParameter.ProductName ?? "All", DbType.String, ParameterDirection.Input);
                parameters.Add("@BatchCode", _selectedParameter.BatchCode ?? "All", DbType.String, ParameterDirection.Input);

                parameters.Add("@ProductUnitValue", _selectedParameter.UnitValue, DbType.String, ParameterDirection.Input);
                parameters.Add("@ProductUnit", _selectedParameter.Unit, DbType.String, ParameterDirection.Input);
                parameters.Add("@FinancialType", _selectedParameter.FinancialType ?? "Gross", DbType.String, ParameterDirection.Input);

                Sales2 = (await _connection.QueryAsync<SaleData>(storedProcedure, parameters, commandType: CommandType.StoredProcedure)).ToList();

                await CalculateTotalIncomeAsync();

                LastMonths = GenerateMonths(_selectedParameter.FromDate.Value, _selectedParameter.ToDate.Value);


                GroupedSales.Clear();

                GroupedSales = Sales2
                    .GroupBy(s => s.ProductName)
                    .ToDictionary(
                        group => group.Key,
                        group => new SaleData
                        {
                            ProductName = group.Key,
                            MonthlySales = LastMonths.ToDictionary(
                                month => month.Name,
                                month => group
                                    .Where(s => s.SaleDate >= month.StartDate && s.SaleDate < month.EndDate)
                                    .Sum(s => s.TotalAmount)
                            )
                        }
                    );


                foreach (var saleData in Sales2)
                {
                    if (!string.IsNullOrEmpty(saleData.ProductName) && !ProductColors.ContainsKey(saleData.ProductName))
                    {
                        ProductColors[saleData.ProductName] = GetRandomColor();
                    }
                }
                return Sales2;
            }
           
            return Sales2;
        }
    }
}
