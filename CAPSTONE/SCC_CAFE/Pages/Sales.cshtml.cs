#nullable enable

using Dapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
#nullable disable
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using SCC_CAFE.Classes;
using SCC_CAFE.Services;
using static System.Runtime.InteropServices.JavaScript.JSType;
using System.Data;
using Microsoft.VisualBasic.FileIO;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Reflection.Metadata;
using ClosedXML.Excel;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using DocumentFormat.OpenXml;
using OpenXmlText = DocumentFormat.OpenXml.Wordprocessing.Text;
using iText.Kernel.Pdf;
using Microsoft.AspNetCore.Authorization;

namespace SCC_CAFE.Pages
{
    [Authorize]
    public class SalesModel : PageModel
    {
        private readonly SqlConnection _connection;
        public SaleDataSelectedValue _selectedParameter;
        private NotificationDisplay _notificationDisplay;

        [BindProperty]
        public SaleData Sale { get; set; }

        public List<SaleSummaryData>  PaymentList { get; set; }

        public List<SaleData> Sales { get; set; }
        public List<SaleData> Sales2 { get; set; } = new();
        public List<SaleData> SummarySales { get; set; } = new();
        public List<string> ProductOptionType { get; set; } = new();
        public List<(string Name, DateTime StartDate, DateTime EndDate)> LastMonths { get; set; } = new();

        public decimal DisplayTotalIncome { get; set; } = 0;

        public bool NotificationAlert { get; set; } = true;
        public List<Products> ExpiredProducts { get; set; }

        public Dictionary<string, SaleData> GroupedSales { get; set; } = new();
        public Dictionary<string, string> ProductColors { get; set; } = new();

        public SalesModel(IConfiguration config, SaleDataSelectedValue selectedParameter, NotificationDisplay _NotificationDisplay)
        {
            _connection = new SqlConnection(config.GetConnectionString("SCCCAFE"));
            _selectedParameter = selectedParameter;
            _notificationDisplay = _NotificationDisplay;
        }

        private DateTime ConvertToPHT(DateTime utcDateTime)
        {
            return TimeZoneInfo.ConvertTimeFromUtc(utcDateTime, TimeZoneInfo.FindSystemTimeZoneById("Asia/Manila"));
        }

        public IActionResult OnPostCloseAlert()
        {

            NotificationAlert = true;
            _notificationDisplay.CloseAlert = NotificationAlert;
            return Page();
        }


        public async Task LoadSummarySalesDataAsync()
        {
            PaymentList = (await _connection.QueryAsync<SaleSummaryData>(
                "EXEC [dbo].[GetSummarySales]")).ToList();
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
                    DisplayTotalIncome = totalProductExpenses;
                }
                else if (_selectedParameter.FinancialType == "Net")
                {
                    DisplayTotalIncome = totalNetAmount;
                }
                else if (_selectedParameter.FinancialType == "Gross")
                {
                    DisplayTotalIncome = totalAmount;  
                }
            }
            else
            {
                DisplayTotalIncome = 0;
            }
        }



        public async Task OnGetAsync(DateTime? fromDate = null, DateTime? toDate = null, int page = 1)
        {
            fromDate ??= ConvertToPHT(DateTime.UtcNow).AddMonths(-3);
            toDate ??= ConvertToPHT(DateTime.UtcNow);

            await LoadSummarySalesDataAsync();
            await LoadSalesDataAsync(fromDate.Value, toDate.Value);
            await LoadProductOptionsAsync();
            ExpiredProducts = _notificationDisplay.GetExpiredProducts();
            NotificationAlert = _notificationDisplay.CloseAlert;

            foreach (var sale in Sales)
            {
                if (!ProductColors.ContainsKey(sale.ProductName))
                {
                    ProductColors[sale.ProductName] = GetRandomColor();
                }
            }
            Sale = new SaleData();
            Sale.FromDate = ConvertToPHT(DateTime.UtcNow).AddMonths(-3);
            Sale.ToDate = ConvertToPHT(DateTime.UtcNow);
            Sale.PaymentType = "All";
            Sale.ProductType = "All";
            Sale.ProductName = "All";
            Sale.BatchCode = "All";
            Sale.Unit = null;
            Sale.FinancialType = "Gross";
            _selectedParameter.FromDate = Sale.FromDate;
            _selectedParameter.ToDate = Sale.ToDate;
            _selectedParameter.PaymentType = Sale.PaymentType;
            _selectedParameter.ProductType = Sale.ProductType;
            _selectedParameter.ProductName = Sale.ProductName;
            _selectedParameter.BatchCode = Sale.BatchCode;
            _selectedParameter.UnitValue = "All";
            _selectedParameter.Unit = "All";
            _selectedParameter.FinancialType = Sale.FinancialType;
            await OnGetPaginatedDataAsync();
            await GetSalesChartAsync();
        }

        private async Task LoadSalesDataAsync(DateTime fromDate, DateTime toDate)
        {
            var sql = "EXEC FilterSales @FromDate, @ToDate, @PaymentType, @ProductType, @ProductName, @BatchCode, @ProductUnitValue, @ProductUnit,  @FinancialType, @PageNumber, @PageSize";
            Sales = (await _connection.QueryAsync<SaleData>(sql, new
            {
                FromDate = fromDate,
                ToDate = toDate,
                PaymentType = "All",
                ProductType = "All",
                ProductName = "All",
                BatchCode = "All",
                ProductUnitValue = "All",
                ProductUnit = "All",
                FinancialType = "Gross",
                PageNumber = 1,
                PageSize = 10

            })).AsList();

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

        private async Task LoadProductOptionsAsync()
        {
            var sql1 = "SELECT DISTINCT Name FROM ProductTypeList";
            ProductOptionType = (await _connection.QueryAsync<string>(sql1)).AsList();
        }

        public string GetRandomColor()
        {
            var rand = new Random();
            return $"#{rand.Next(0x1000000):X6}";
        }

        public async Task<IActionResult> OnPostFilterAsync()
        {
            await LoadSummarySalesDataAsync();

            var storedProcedure = "[dbo].[FilterSales]";
            var parameter = new DynamicParameters();
            parameter.Add("@FromDate", Sale.FromDate, DbType.Date, ParameterDirection.Input);
            parameter.Add("@ToDate", Sale.ToDate, DbType.Date, ParameterDirection.Input);
            parameter.Add("@PaymentType", Sale.PaymentType, DbType.String, ParameterDirection.Input);
            parameter.Add("@ProductType", Sale.ProductType, DbType.String, ParameterDirection.Input);
            parameter.Add("@ProductName", Sale.ProductName, DbType.String, ParameterDirection.Input);
            parameter.Add("@BatchCode", Sale.BatchCode ?? "All", DbType.String, ParameterDirection.Input);
            
            var unitParts = Sale.Unit?.Split(' '); 
            string unitValue = unitParts?.Length > 0 ? unitParts[0] : null;
            string unit = unitParts?.Length > 1 ? unitParts[1] : null;

            parameter.Add("@ProductUnitValue", unitValue, DbType.String, ParameterDirection.Input);
            parameter.Add("@ProductUnit", unit, DbType.String, ParameterDirection.Input);
            parameter.Add("@FinancialType", Sale.FinancialType, DbType.String, ParameterDirection.Input);
            parameter.Add("@PageNumber", Sale.PageNumber, DbType.Int32, ParameterDirection.Input);
            parameter.Add("@PageSize", Sale.PageSize, DbType.Int32, ParameterDirection.Input);

            _selectedParameter.FromDate = Sale.FromDate;
            _selectedParameter.ToDate = Sale.ToDate;
            _selectedParameter.PaymentType = Sale.PaymentType;
            _selectedParameter.ProductType = Sale.ProductType;
            _selectedParameter.ProductName = Sale.ProductName;
            if(Sale.BatchCode == null)
            {
                var BatchCode = "All";
                _selectedParameter.BatchCode = BatchCode;
            }
            else
            {
                _selectedParameter.BatchCode = Sale.BatchCode;
            }
            _selectedParameter.UnitValue = unitValue;
            _selectedParameter.Unit = unit;
            _selectedParameter.FinancialType = Sale.FinancialType;

            Sales = (await _connection.QueryAsync<SaleData>(storedProcedure, parameter, commandType: CommandType.StoredProcedure)).ToList();
            await GetSalesChartAsync();

            await OnGetPaginatedDataAsync();
            await LoadProductOptionsAsync();
            return Page();
        }

        public async Task<List<SaleData>> GetSalesChartAsync()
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

            LastMonths = GenerateMonths(_selectedParameter.FromDate.Value, _selectedParameter.ToDate.Value);

            GroupedSales.Clear();

            if (Sales2 != null && Sales2.Any()) 
            {
                GroupedSales = Sales2
                    .GroupBy(s => s.ProductName)
                    .ToDictionary(
                        group => group.Key,
                        group => new SaleData
                        {
                            ProductName = group.Key,
                            MonthlySales = LastMonths.ToDictionary(
                                month => month.Name,
                                month =>
                                {
                                    
                                    decimal totalAmount = 0;

                                    if (_selectedParameter.FinancialType == "Net")
                                    {
                                        totalAmount = group
                                            .Where(s => s.SaleDate >= month.StartDate && s.SaleDate < month.EndDate)
                                            .Sum(s => s.Net);  
                                    }
                                    else if (_selectedParameter.FinancialType == "Expenses")
                                    {
                                        totalAmount = group
                                            .Where(s => s.SaleDate >= month.StartDate && s.SaleDate < month.EndDate)
                                            .Sum(s => s.ProductExpenses);  
                                    }
                                    else if (_selectedParameter.FinancialType == "Gross")
                                    {
                                        totalAmount = group
                                            .Where(s => s.SaleDate >= month.StartDate && s.SaleDate < month.EndDate)
                                            .Sum(s => s.TotalAmount); 
                                    }

                                    return totalAmount;
                                }
                            )
                        }
                    );
            }
            else
            {
                GroupedSales = new Dictionary<string, SaleData>();
            }
            await CalculateTotalIncomeAsync();
            foreach (var saleData in Sales2)
            {
                if (!string.IsNullOrEmpty(saleData.ProductName) && !ProductColors.ContainsKey(saleData.ProductName))
                {
                    ProductColors[saleData.ProductName] = GetRandomColor();
                }
            }
            return Sales2;
        }

        public async Task<IActionResult> OnGetProductOptionNamesAsync(string productType)
        {
            try
            {
                var sql = productType.ToLower() == "All"
                    ? "SELECT DISTINCT ProductName FROM Sales WHERE ProductName IS NOT NULL"
                    : "SELECT DISTINCT ProductName FROM Sales WHERE ProductType = @ProductType AND ProductName IS NOT NULL";

                var productOptions = await _connection.QueryAsync<string>(sql, new { ProductType = productType });
                return new JsonResult(productOptions);
            }
            catch (Exception ex)
            {
                return new JsonResult(new { success = false, message = ex.Message });
            }
        }

        public async Task<IActionResult> OnGetProductOptionUnitsAsync(string productType, string productName)
        {
            try
            {
                var sql = @"
                      SELECT DISTINCT 
                      Unit, UnitValue, CONCAT(UnitValue, ' ', Unit) AS FullUnit
                      FROM Sales 
                      WHERE ProductType = @ProductType 
                      AND ProductName = @ProductName";

                var productUnits = await _connection.QueryAsync<UnitOption>(sql, new { ProductType = productType, ProductName = productName });

                if (productUnits == null || !productUnits.Any())
                {
                    return new JsonResult(new { success = false, message = "No units found" });
                }

                return new JsonResult(productUnits); 
            }
            catch (Exception ex)
            {
                return new JsonResult(new { success = false, message = ex.Message });
            }
        }

        public async Task<IActionResult> OnGetPaginatedDataAsync(int currentPage = 1, string customerName = null)
        {
            int pageSize = 10; 
            var storedProcedure = "[dbo].[PaginatedDataFilterSales]";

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
            parameters.Add("@PageNumber", currentPage, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@PageSize", pageSize, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@CustomerName", customerName, DbType.String, ParameterDirection.Input);

            var sales = (await _connection.QueryAsync<SaleData>(storedProcedure, parameters, commandType: CommandType.StoredProcedure)).ToList();

            var totalCountQuery = @"
            SELECT 
            COUNT(*)
            FROM Sales s
            WHERE   s.SaleDate BETWEEN @FromDate AND @ToDate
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
            );
            ";
            var totalCountParameters = new DynamicParameters(parameters);
            _selectedParameter.totalCount = await _connection.ExecuteScalarAsync<int>(totalCountQuery, totalCountParameters);
            _selectedParameter.totalPages = (int)Math.Ceiling(_selectedParameter.totalCount / (double)pageSize);


            return new JsonResult(new
            {
                ProductTypeChecker = _selectedParameter.ProductType,
                Data = sales,
                CurrentPage = currentPage,
                TotalPages = _selectedParameter.totalPages
            });
        }
        private string CapitalizeFirstLetter(string input)
        {
            if (string.IsNullOrEmpty(input))
                return input;  

            return char.ToUpper(input[0]) + input.Substring(1).ToLower();  
        }

        public async Task<IActionResult> OnGetExportToExcel()
        {
            if (Sales2 == null || !Sales2.Any())
            {
                await GetSalesChartAsync();  
            }
            
            var data = Sales2;

            using (var workbook = new XLWorkbook())
            {
                var worksheet = workbook.Worksheets.Add("Sheet1");

                worksheet.Cell(1, 1).Value = "Order Number";
                worksheet.Cell(1, 2).Value = "Customer Name";
                worksheet.Cell(1, 3).Value = "Product Type";
                worksheet.Cell(1, 4).Value = "Product Name";
                worksheet.Cell(1, 5).Value = "Unit";
                worksheet.Cell(1, 6).Value = "Discount";
                worksheet.Cell(1, 7).Value = "Payment Type";
                worksheet.Cell(1, 8).Value = "Batch Code";
                worksheet.Cell(1, 9).Value = "SaleDate";
                worksheet.Cell(1, 10).Value = "Expenses";
                worksheet.Cell(1, 11).Value = "Net";
                worksheet.Cell(1, 12).Value = "Total Amount";
                worksheet.Column(11).Width = 8;

               
                int row = 2;  
                foreach (var item in data)
                {
                    worksheet.Cell(row, 1).Value = item.OrderNumber;
                    worksheet.Cell(row, 2).Value = item.CustomerName;
                    worksheet.Cell(row, 3).Value = item.ProductType;
                    worksheet.Cell(row, 4).Value = item.ProductName;
                    worksheet.Cell(row, 5).Value = item.UnitNameAndValue;
                    worksheet.Cell(row, 6).Value = item.Quantity;
                    worksheet.Cell(row, 7).Value = CapitalizeFirstLetter(item.PaymentType);
                    worksheet.Cell(row, 8).Value = item.BatchCode;
                    worksheet.Cell(row, 9).Value = item.SaleDate;
                    worksheet.Cell(row, 10).Value = item.ProductExpenses;
                    worksheet.Cell(row, 11).Value = item.Net;
                    worksheet.Cell(row, 12).Value = item.TotalAmount;
                    worksheet.Column(11).Width = 8;
                    worksheet.Column(12).Width = 15;

                    row++;
                }

                

               
                for (int col = 1; col <= 13; col++)
                {
                    worksheet.Column(col).AdjustToContents();  
                    worksheet.Column(col).Width += 2;  
                }

                using (var stream = new MemoryStream())
                {
                    workbook.SaveAs(stream);
                    var fileName = "SCC-CAFE.xlsx";
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);  
                }
            }
        }

        public async Task<IActionResult> OnGetExportTableToPDF()
        {
            if (Sales2 == null || !Sales2.Any())
            {
                await GetSalesChartAsync();
            }

            var data = Sales2;

            using (var stream = new MemoryStream())
            {
                var writer = new PdfWriter(stream);
                var pdf = new PdfDocument(writer);
                var document = new iText.Layout.Document(pdf);  

                document.Add(new iText.Layout.Element.Paragraph("Exported Table Data"));

                var table = new iText.Layout.Element.Table(13);

                // Add header cells
                table.AddHeaderCell("OrderNumber");
                table.AddHeaderCell("CustomerName");
                table.AddHeaderCell("ProductType");
                table.AddHeaderCell("ProductName");
                table.AddHeaderCell("Unit");
                table.AddHeaderCell("Discount");
                table.AddHeaderCell("Quantity");
                table.AddHeaderCell("PaymentType");
                table.AddHeaderCell("SaleDate");
                table.AddHeaderCell("Expenses");
                table.AddHeaderCell("Net");
                table.AddHeaderCell("TotalAmount");

                foreach (var item in data)
                {
                    table.AddCell(new iText.Layout.Element.Cell().Add(new iText.Layout.Element.Paragraph(item.OrderNumber.ToString())));
                    table.AddCell(new iText.Layout.Element.Cell().Add(new iText.Layout.Element.Paragraph(item.CustomerName)));
                    table.AddCell(new iText.Layout.Element.Cell().Add(new iText.Layout.Element.Paragraph(item.ProductType)));
                    table.AddCell(new iText.Layout.Element.Cell().Add(new iText.Layout.Element.Paragraph(item.ProductName)));
                    table.AddCell(new iText.Layout.Element.Cell().Add(new iText.Layout.Element.Paragraph(item.UnitNameAndValue)));
                    table.AddCell(new iText.Layout.Element.Cell().Add(new iText.Layout.Element.Paragraph(item.Discount.ToString())));
                    table.AddCell(new iText.Layout.Element.Cell().Add(new iText.Layout.Element.Paragraph(item.Quantity.ToString())));
                    table.AddCell(new iText.Layout.Element.Cell().Add(new iText.Layout.Element.Paragraph(item.PaymentType)));
                    table.AddCell(new iText.Layout.Element.Cell().Add(new iText.Layout.Element.Paragraph(item.SaleDate.ToString())));
                    table.AddCell(new iText.Layout.Element.Cell().Add(new iText.Layout.Element.Paragraph(item.Expenses.ToString())));
                    table.AddCell(new iText.Layout.Element.Cell().Add(new iText.Layout.Element.Paragraph(item.Net.ToString())));
                    table.AddCell(new iText.Layout.Element.Cell().Add(new iText.Layout.Element.Paragraph(item.TotalAmount.ToString())));
                }

                document.Add(table);
                document.Close();

                var fileName = "exported_table.pdf";
                return File(stream.ToArray(), "application/pdf", fileName); 
            }
        }


        public class UnitOption
        {
            public string Unit { get; set; }
            public string UnitValue { get; set; }
            public string FullUnit { get; set; }
        }

        public class TotalIncomeData
        {
            public decimal TotalProductExpenses { get; set; }

            public decimal TotalAmount { get; set; }

            public decimal TotalNetAmount { get; set; }
        }
    }
}
