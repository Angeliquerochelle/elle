#nullable disable
using Dapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;
using SCC_CAFE.Classes;
using SCC_CAFE.Services;
using System.Data;

namespace SCC_CAFE.Pages
{
    [Authorize]
    public class TableModel : PageModel
    {
        private readonly SqlConnection _connection;
        public SaleDataSelectedValue _selectedParameter;
        public List<SaleData> Sales2 { get; set; }

        public TableModel(IConfiguration config, SaleDataSelectedValue _parameter)
        {
            _selectedParameter = _parameter;
            _connection = new SqlConnection(config.GetConnectionString("SCCCAFE"));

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

                return Sales2;
            }
            
            return Sales2;
        }
    }
}
