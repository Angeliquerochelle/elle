#nullable disable
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SCC_CAFE.Classes;
using Dapper;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Data.Common;
using Microsoft.AspNetCore.Authorization;
using SCC_CAFE.Services;
namespace SCC_CAFE.Pages
{
    [Authorize]
    public class ProductsModel : PageModel
    {
        private readonly SqlConnection connectionString;
        private readonly IConfiguration config;
        private NotificationDisplay _notificationDisplay;

        public ProductsModel(IConfiguration _config, NotificationDisplay _NotificationDisplay)
        {
            config = _config;
            connectionString = new SqlConnection(config.GetConnectionString("SCCCAFE"));
            _notificationDisplay = _NotificationDisplay;
        }

        [BindProperty]
        public string dateOption { get; set; }

        [BindProperty]

        public bool IncludeAlcoholPercentage { get; set; }


        [BindProperty]

        public bool IncludeExpirationDate { get; set; }

        [BindProperty]

        public DateTime specificDate { get; set; }

        [BindProperty]
        public Products Product { get; set; }

        private string localAlcoholPercentage {  set; get; }

        private DateTime? localExpirationDate { set; get; }
        public DateTime currentMonth { get; set; }
        public string Month { get; set; }
        public List<string> ProductTypeList { get; set; }
        public List<string> UnitList { get; set; }
        public List<Products> Products { get; set; }
        public List<ProductTypeGroup> ProductTypeGroups { get; set; }
        public List<MonthGroup2> MonthGroups { get; set; }

        public bool NotificationAlert { get; set; } = true;
        public List<Products> ExpiredProducts { get; set; }

        public void OnGet()
        {
            LoadProducts();
            currentMonth = DateTime.Now;
            ExpiredProducts = _notificationDisplay.GetExpiredProducts();
            NotificationAlert = _notificationDisplay.CloseAlert;
            DeleteProductsWithZeroQuantity();
        }

        public IActionResult OnPostCloseAlert()
        {

            NotificationAlert = true;
            _notificationDisplay.CloseAlert = NotificationAlert;
            return Page();
        }

        private void DeleteProductsWithZeroQuantity()
        {
            string deleteQuery = @"
                       BEGIN TRANSACTION;

                       BEGIN TRY
                       DELETE FROM Products
                       WHERE Quantity = 0;

                        COMMIT TRANSACTION;
                       END TRY
                       BEGIN CATCH
                       ROLLBACK TRANSACTION;
                       END CATCH;";

            connectionString.Execute(deleteQuery);
        }

        private void LoadProducts()
        {
            Products = connectionString.Query<Products>("GetProducts", commandType: CommandType.StoredProcedure).AsList();

            ProductTypeList = connectionString.Query<string>("SELECT [Name] FROM [dbo].[ProductTypeList] WHERE [Name] != 'none'").AsList();
            UnitList = connectionString.Query<string>("SELECT [Name] FROM [dbo].[ProductUnitList] WHERE [Name] != 'none'").AsList();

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





        #region -- AddProduct --
        public IActionResult OnPostAddProduct()
        {
            if (Product.SelectedOptionName == "other")
            {
                if (Product.SelectedOptionType == "other")
                {
                    if (Product.SelectedOptionUnit == "other")
                    {
                        Product.ProductName = Product.OtherOptionName;
                        Product.ProductType = Product.OtherOptionType;
                        Product.Unit = Product.OtherOptionUnit;
                        addProduct(Product);
                        return new JsonResult(new { success = true });
                    }
                    else
                    {
                        Product.ProductName = Product.OtherOptionName;
                        Product.ProductType = Product.OtherOptionType;
                        Product.Unit = Product.SelectedOptionUnit;
                        addProduct(Product);
                        return new JsonResult(new { success = true });
                    }

                }
                else
                {
                    if (Product.SelectedOptionUnit == "other")
                    {
                        Product.ProductName = Product.OtherOptionName;
                        Product.ProductType = Product.SelectedOptionType;
                        Product.Unit = Product.OtherOptionUnit;
                        addProduct(Product);
                        return new JsonResult(new { success = true });
                    }
                    else
                    {
                        Product.ProductName = Product.OtherOptionName;
                        Product.ProductType = Product.SelectedOptionType;
                        Product.Unit = Product.SelectedOptionUnit;
                        addProduct(Product);
                        return new JsonResult(new { success = true });
                    }
                }
            }
            else 
            {
                if (Product.SelectedOptionType == "other")
                {
                    if (Product.SelectedOptionUnit == "other")
                    {

                        Product.ProductName = Product.SelectedOptionName;
                        Product.ProductType = Product.OtherOptionType;
                        Product.Unit = Product.OtherOptionUnit;
                        addProduct(Product);
                        return new JsonResult(new { success = true });
                    }
                    else
                    {
                        Product.ProductName = Product.SelectedOptionName;
                        Product.ProductType = Product.OtherOptionType;
                        Product.Unit = Product.SelectedOptionUnit;
                        addProduct(Product);
                        return new JsonResult(new { success = true });
                    }

                }
                else
                {
                    if (Product.SelectedOptionUnit == "other")
                    {
                        Product.ProductName = Product.SelectedOptionName;
                        Product.ProductType = Product.SelectedOptionType;
                        Product.Unit = Product.OtherOptionUnit;
                        addProduct(Product);
                        return new JsonResult(new { success = true });
                    }
                    else
                    {
                        Product.ProductName = Product.SelectedOptionName;
                        Product.ProductType = Product.SelectedOptionType;
                        Product.Unit = Product.SelectedOptionUnit;
                        addProduct(Product);
                        return new JsonResult(new { success = true });
                    }
                }
            }
        }
        #endregion
        public IActionResult OnPostUpdateProduct()
        {
            if (ModelState.IsValid)
            {
                var sqlString = "[dbo].[UpdateProduct]";
                var parameter = new DynamicParameters();
                parameter.Add("@ProductId", Product.ProductId, DbType.Int32, ParameterDirection.Input);
                parameter.Add("@Quantity", Product.Quantity, DbType.Int32, ParameterDirection.Input);
                parameter.Add("@Price", Product.Price, DbType.Decimal, ParameterDirection.Input);
                parameter.Add("@Expenses", Product.Expenses, DbType.Decimal, ParameterDirection.Input);

                connectionString.Execute(sqlString, parameter, commandType: CommandType.StoredProcedure);

                return RedirectToPage("/Products");
            }
            return RedirectToPage("/Products");
        }

        public IActionResult OnGetProductNames(string typeName)
        {
            using (var connection = new SqlConnection(connectionString.ConnectionString))
            {
                connection.Open();
                var sqlQuery = @"
                    SELECT pn.[Name] as productNames
                    FROM [dbo].[ProductNameList] pn
                    INNER JOIN [dbo].[ProductTypeList] pt ON pn.[TypeId] = pt.[Id]
                     WHERE pt.[Name] = @TypeName";
                var productNames = connection.Query<string>(
                    sqlQuery,
                    new { TypeName = typeName },
                    commandType: CommandType.Text
                ).ToList();

                return new JsonResult(productNames);
            }
        }


        public JsonResult OnGetFindProductId(int productId)
        {
            Product = FindProductById(productId);
            return new JsonResult(Product);
        }

        public IActionResult OnPostDeleteProduct(int productId)
        {
            var sqlString = "DELETE FROM [dbo].[Products] WHERE Id = @ProductId";
            var parameter = new { ProductId = productId };
            connectionString.Execute(sqlString, parameter);
            return RedirectToPage("/Products");
        }

        public Products FindProductById(int productId)
        {
            var sqlString = "[dbo].[FindProductById]";
            var parameter = new { ProductId = productId };
            return connectionString.Query<Products>(sqlString, parameter).FirstOrDefault();

        }
        public void addProduct(Products products)
        {
            if(dateOption == "today")
            {
                var philippineTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Asia/Manila");
                products.CreatedDate = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, philippineTimeZone);
            }
            else if(dateOption == "specific")
            {
                products.CreatedDate = specificDate;
            }

            if(IncludeAlcoholPercentage == true || products.ProductType == "Wine")
            {
                localAlcoholPercentage = products.AlcoholPercentage;
            }
            else
            {
                localAlcoholPercentage = null;
            }

            if(IncludeExpirationDate == true || products.ProductType == "Juice")
            {
                localExpirationDate = products.ExpirationDate;
            }
            else
            {
                localExpirationDate = null;
            }
            var soldProducts = 0;

            var sqlString = "[dbo].[AddProduct]";
            var parameter = new DynamicParameters();
            parameter.Add("@ProductName", products.ProductName, DbType.String, ParameterDirection.Input);
            parameter.Add("@ProductType", products.ProductType, DbType.String, ParameterDirection.Input);
            parameter.Add("@BatchCode", products.BatchCode, DbType.String, ParameterDirection.Input);
            parameter.Add("@Quantity", products.Quantity, DbType.Int32, ParameterDirection.Input);
            parameter.Add("@Unit", products.Unit, DbType.String, ParameterDirection.Input);
            parameter.Add("@UnitValue", products.UnitValue, DbType.String, ParameterDirection.Input);
            parameter.Add("@Price", products.Price, DbType.Decimal, ParameterDirection.Input);
            parameter.Add("@ExpensesType", products.SelectedOptionExpensesType, DbType.String, ParameterDirection.Input);
            parameter.Add("@Expenses", products.Expenses, DbType.Decimal, ParameterDirection.Input);
            parameter.Add("@SoldProducts", soldProducts, DbType.Int32, ParameterDirection.Input);
            parameter.Add("@CreatedDate", products.CreatedDate, DbType.DateTime, ParameterDirection.Input); 
            parameter.Add("@ExpirationDate", localExpirationDate, DbType.DateTime, ParameterDirection.Input); 
            parameter.Add("@AlcoholPercentage", localAlcoholPercentage, DbType.String, ParameterDirection.Input); 

            connectionString.Execute(sqlString, parameter, commandType: CommandType.StoredProcedure);
        }


    }

}

