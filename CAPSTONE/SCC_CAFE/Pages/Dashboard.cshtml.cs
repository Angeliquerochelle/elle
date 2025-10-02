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
    public class DashboardModel : PageModel
    {
        private readonly SqlConnection _connection;

        private NotificationDisplay _notificationDisplay;
        public List<SaleData> SummarySales { get; set; } = new();

        public List<Products> ExpiredProducts { get; set; }

        public List<string> LastMonths { get; set; } = new();
        public Dictionary<string, SaleData> GroupedSales { get; set; } = new();
        public Dictionary<string, string> ProductColors { get; set; } = new();
        public List<ProductTypeGroup2> ProductTypeGroups { get; set; }
        public DateTime currentMonth { get; set; }
        public List<Products> Products { get; set; } = new();

        public bool NotificationAlert { get; set; } = true;
        public decimal DailySales { get; set; }
        public decimal WeeklySales { get; set; }
        public decimal MonthlySales { get; set; }
        public decimal YearlySales { get; set; }
        public DashboardModel(IConfiguration config, NotificationDisplay _NotificationDisplay) 
        {
            _connection = new SqlConnection(config.GetConnectionString("SCCCAFE"));
            _notificationDisplay = _NotificationDisplay;
        }
        public async Task OnGetAsync()
        {
            await LoadSalesDataChartAsync();
            await LoadSalesDataAsync();
            foreach (var sale in SummarySales)
            {
                ProductColors[sale.ProductType] = GetRandomColor(); 
            }

            LastMonths = GetLastMonths(DateTime.Now);  
           
            currentMonth = DateTime.Now;

            LoadProducts();

            ExpiredProducts = _notificationDisplay.GetExpiredProducts();
            NotificationAlert = _notificationDisplay.CloseAlert;
        }

        public IActionResult OnPostCloseAlert()
        {

            NotificationAlert = true;
            _notificationDisplay.CloseAlert = NotificationAlert;
            return Page();
        }

        private async Task LoadSalesDataAsync()
        {
        
        var dailySalesQuery = "SELECT SUM(TotalAmount) AS TotalSales FROM Sales WHERE SaleDate >= CAST(GETDATE() AS DATE)";
        var weeklySalesQuery = "SELECT SUM(TotalAmount) AS TotalSales FROM Sales WHERE SaleDate >= DATEADD(week, DATEDIFF(week, 0, GETDATE()), 0)";
        var monthlySalesQuery = "SELECT SUM(TotalAmount) AS TotalSales FROM Sales WHERE SaleDate >= DATEADD(month, DATEDIFF(month, 0, GETDATE()), 0)";
        var yearlySalesQuery = "SELECT SUM(TotalAmount) AS TotalSales FROM Sales WHERE SaleDate >= DATEADD(year, DATEDIFF(year, 0, GETDATE()), 0)";

            
            DailySales = (await _connection.QueryFirstOrDefaultAsync<decimal?>(dailySalesQuery)) ?? 0m;
            WeeklySales = (await _connection.QueryFirstOrDefaultAsync<decimal?>(weeklySalesQuery)) ?? 0m;
            MonthlySales = (await _connection.QueryFirstOrDefaultAsync<decimal?>(monthlySalesQuery)) ?? 0m;
            YearlySales = (await _connection.QueryFirstOrDefaultAsync<decimal?>(yearlySalesQuery)) ?? 0m;
        }
        private async Task LoadSalesDataChartAsync()
        {
            
            var philippineTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Asia/Manila");
            var toDate = TimeZoneInfo.ConvertTime(DateTime.UtcNow, philippineTimeZone);

           
            var sql = "EXEC DashboardChartSales @ToDate";

            
            SummarySales = (await _connection.QueryAsync<SaleData>(
                sql,
                new { ToDate = toDate }
            )).AsList();

           
            if (SummarySales == null || !SummarySales.Any())
            {
                
                
                GroupedSales = new Dictionary<string, SaleData>();
                LastMonths = new List<string>();  
                return; 
            }

            
            LastMonths = GetLastMonths(toDate);  

            
            GroupedSales = SummarySales
                .GroupBy(sale => sale.ProductType)
                .ToDictionary(
                    group => group.Key,
                    group => new SaleData
                    {
                        
                        Month4Sales = group.Sum(sale => sale.Month1Sales), 
                        Month3Sales = group.Sum(sale => sale.Month2Sales),
                        Month2Sales = group.Sum(sale => sale.Month3Sales),
                        Month1Sales = group.Sum(sale => sale.Month4Sales)  
                    });
        }



        private List<string> GetLastMonths(DateTime? toDate, DateTime? fromDate = null, int monthsToShow = 4)
        {
            var months = new List<string>();
            DateTime currentDate = toDate ?? DateTime.Now;

           
            DateTime maxSaleDate = SummarySales.Any() ? SummarySales.Max(sale => sale.SaleDate) : currentDate;
            if (maxSaleDate == DateTime.MinValue)
            {
                maxSaleDate = currentDate;
            }

            DateTime startDate = maxSaleDate.AddMonths(-monthsToShow + 1); 

            
            if (fromDate.HasValue)
            {
                startDate = fromDate.Value;
            }

            
            while (startDate <= currentDate)
            {
                if (startDate >= (fromDate ?? DateTime.MinValue) && startDate <= (toDate ?? DateTime.MaxValue))
                {
                    months.Add(startDate.ToString("MMMM yyyy"));
                }

                startDate = startDate.AddMonths(1);
            }

            return months;
        }
        public string GetRandomColor()
        {
            Random rand = new Random();
            string color = "#";
            for (int i = 0; i < 6; i++)
            {
                color += rand.Next(0, 16).ToString("X"); 
            }
            return color;
        }
        private void LoadProducts()
        {
            
            Products = _connection.Query<Products>("GetProducts", commandType: CommandType.StoredProcedure).AsList();
           
            var groupedByTypeAndMonth = Products
                .GroupBy(p => p.ProductType)  
                .Select(typeGroup => new ProductTypeGroup2
                {
                    ProductType = typeGroup.Key,
                    MonthGroups = typeGroup
                        .GroupBy(p => p.Month)  
                        .Select(monthGroup => new MonthGroup3
                        {
                            Month = monthGroup.Key,
                            ProductList = monthGroup.ToList()
                        })
                        .ToList()
                })
                .ToList();

            
            ProductTypeGroups = groupedByTypeAndMonth; 

        }
    }
    public class ProductTypeGroup2
    {
        public string ProductType { get; set; }
        public List<MonthGroup3> MonthGroups { get; set; }
    }

    public class MonthGroup3
    {
        public string Month { get; set; }
        public List<Products> ProductList { get; set; }
    }
}
