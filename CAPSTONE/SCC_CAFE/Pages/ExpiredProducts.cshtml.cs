using Dapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;
using SCC_CAFE.Classes;
using SCC_CAFE.Services;
using System.Data;
#nullable disable

namespace SCC_CAFE.Pages
{
    [Authorize]
    public class ExpiredProductsModel : PageModel
    {
        private readonly SqlConnection connectionString;
        private readonly IConfiguration config;
        private NotificationDisplay _notificationDisplay;
        public ExpiredProductsModel(IConfiguration _config, NotificationDisplay _NotificationDisplay)
        {
            config = _config;
            connectionString = new SqlConnection(config.GetConnectionString("SCCCAFE"));
            _notificationDisplay = _NotificationDisplay;
        }
        public List<Products> Products { get; set; }
        public List<ProductTypeGroup> ProductTypeGroups { get; set; }
        public List<MonthGroup2> MonthGroups { get; set; }
        public DateTime currentMonth { get; set; }

        public bool NotificationAlert { get; set; } = true;
        public List<Products> ExpiredProducts { get; set; }
        public void OnGet()
        {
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

        private void LoadProducts()
        {
            Products = connectionString.Query<Products>("GetExpiredProducts", commandType: CommandType.StoredProcedure).AsList();

            var groupedByTypeAndMonth = Products
                .GroupBy(p => p.ProductType)
                .Select(typeGroup => new ProductTypeGroup
                {
                    ProductType = typeGroup.Key,
                    MonthGroups = typeGroup
                        .GroupBy(p => p.Month)
                        .Select(monthGroup => new MonthGroup2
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

}
