#nullable disable

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Dapper;
using System.Data;
using Microsoft.Data.SqlClient;
using SCC_CAFE.Classes;
using SCC_CAFE.Services;
using System.Data.Common;
using Microsoft.AspNetCore.Authorization;
using iText.Layout.Properties;
using DocumentFormat.OpenXml.Bibliography;

namespace SCC_CAFE.Pages
{
    [Authorize]
    public class OrdersModel : PageModel
    {
        private readonly SqlConnection connectionString;
        private readonly IConfiguration config;
        private OrderProductAvailability orderProductAvailability;
        private NotificationDisplay _notificationDisplay;

        public OrdersModel(IConfiguration _config, OrderProductAvailability _orderProductAvailability, NotificationDisplay _NotificationDisplay)
        {
            config = _config;
            connectionString = new SqlConnection(config.GetConnectionString("SCCCAFE"));
            orderProductAvailability = _orderProductAvailability;
            _notificationDisplay = _NotificationDisplay;
        }

        [BindProperty]
        public ModeOfPayment paymentParameter { get; set; }

        [BindProperty]
        public string AddPaymentTypeParameter { get; set; }

        [BindProperty]
        public Order order { get; set; }

        [BindProperty]
        public Order orderNumber { get; set; } = new Order();

        [BindProperty]
        public Products Product { get; set; }

        public List<ModeOfPayment> PaymentList { get; set; }
        public List<string> ProductTypes { get; set; } = new List<string>();
        public List<string> ProductAdditionals { get; set; } = new List<string>();

        public bool NotificationAlert { get; set; } = true;
        public List<Products> ExpiredProducts { get; set; }

        public void OnGet()
        {
            ALlList();
            ExpiredProducts = _notificationDisplay.GetExpiredProducts();
            NotificationAlert = _notificationDisplay.CloseAlert;
            DeleteProductsWithZeroQuantity();
        }

        public void ALlList()
        {
            PaymentList = connectionString.Query<ModeOfPayment>("SELECT MOPName as ModeOfPayments, ModeOfPaymenId as ModeOfPaymentId FROM ModeOfPaymentLists").AsList();
            ProductTypes = connectionString.Query<string>("SELECT Type as ProductTypes FROM Products WHERE Type != 'Additional'").AsList();
            ProductAdditionals = connectionString.Query<string>("SELECT Name as ProductAdditionals FROM Products WHERE Type = 'Additional'").AsList();
            orderNumber.OrderNumber = GetNextOrderNumber();
        }

        private int GetNextOrderNumber()
        {
            string query = "SELECT ISNULL(MAX(OrderNumber), 0) + 1 FROM Sales";
            return connectionString.ExecuteScalar<int>(query);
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

        public IActionResult OnGetProductNames(string typeName)
        {
            var philippineTime = TimeZoneInfo.ConvertTime(DateTime.UtcNow, TimeZoneInfo.FindSystemTimeZoneById("Asia/Manila"));
            using (var connection = new SqlConnection(connectionString.ConnectionString))
            {
                connection.Open();
                var sqlQuery = "SELECT [Name] FROM [dbo].[Products] WHERE [Type] = @TypeName AND (ExpirationDate IS NULL OR ExpirationDate > @CurrentDate)";
                var productNames = connection.Query<string>(sqlQuery, new { TypeName = typeName, CurrentDate = philippineTime }, commandType: CommandType.Text).ToList();

                return new JsonResult(productNames);
            }
        }

        public IActionResult OnGetBatchCode(string productName)
        {
            var philippineTime = TimeZoneInfo.ConvertTime(DateTime.UtcNow, TimeZoneInfo.FindSystemTimeZoneById("Asia/Manila"));
            using (var connection = new SqlConnection(connectionString.ConnectionString))
            {
                connection.Open();

                var sqlQuery = @"
                  SELECT DISTINCT [BatchCode] 
                  FROM [dbo].[Products]
                  WHERE [Name] = @ProductName 
                  AND (ExpirationDate IS NULL OR ExpirationDate > @CurrentDate)";

                var batchCode = connection.Query<string>(
                    sqlQuery,
                    new { ProductName = productName, CurrentDate = philippineTime },
                    commandType: CommandType.Text
                ).ToList();

                return new JsonResult(batchCode);
            }
        }
        public IActionResult OnGetUnitTypes(string productName, string batchCode)
        {
            var philippineTime = TimeZoneInfo.ConvertTime(DateTime.UtcNow, TimeZoneInfo.FindSystemTimeZoneById("Asia/Manila"));
            using (var connection = new SqlConnection(connectionString.ConnectionString))
            {
                connection.Open();

                var sqlQuery = @"
                  SELECT DISTINCT [Unit] 
                  FROM [dbo].[Products]
                  WHERE [Name] = @ProductName AND [BatchCode] = @BatchCode
                  AND (ExpirationDate IS NULL OR ExpirationDate > @CurrentDate)";

                var unitTypes = connection.Query<string>(
                    sqlQuery,
                    new { ProductName = productName, BatchCode = batchCode, CurrentDate = philippineTime },
                    commandType: CommandType.Text
                ).ToList();

                return new JsonResult(unitTypes);
            }
        }


        public IActionResult OnGetUnitValues(string productName, string batchCode, string unitType)
        {
            var philippineTime = TimeZoneInfo.ConvertTime(DateTime.UtcNow, TimeZoneInfo.FindSystemTimeZoneById("Asia/Manila"));
            string query = @"
                 SELECT DISTINCT [UnitValue]
                 FROM [dbo].[Products]
                 WHERE [Name] = @ProductName AND [BatchCode] = @BatchCode AND  [Unit] = @UnitType  AND (ExpirationDate IS NULL OR ExpirationDate > @CurrentDate)";

            using (var connection = new SqlConnection(connectionString.ConnectionString))
            {
                connection.Open();

                var unitValues = connection.Query<string>(query, new { ProductName = productName, BatchCode = batchCode, UnitType = unitType, CurrentDate = philippineTime }).ToList();

                return new JsonResult(unitValues);
            }
        }
        public IActionResult OnGetAlcoholPercentage(string productName, string batchCode, string unitType, string unitValue)
        {
            var philippineTime = TimeZoneInfo.ConvertTime(DateTime.UtcNow, TimeZoneInfo.FindSystemTimeZoneById("Asia/Manila"));

            string query = @"
                  SELECT DISTINCT [AlcoholPercentage]
                  FROM [dbo].[Products]
                  WHERE [Name] = @ProductName 
                  AND [BatchCode] = @BatchCode 
                  AND [Unit] = @UnitType 
                  AND [UnitValue] = @UnitValue  
                  AND (ExpirationDate IS NULL OR ExpirationDate > @CurrentDate)
                  AND AlcoholPercentage IS NOT NULL";

            using (var connection = new SqlConnection(connectionString.ConnectionString))
            {
                connection.Open();

                var AlcoholPercentage = connection.Query<string>(query, new
                {
                    ProductName = productName,
                    BatchCode = batchCode,
                    UnitType = unitType,
                    UnitValue = unitValue,
                    CurrentDate = philippineTime
                }).ToList();

                return new JsonResult(AlcoholPercentage);
            }
        }


        public IActionResult OnPostOrderAsync()
        {
            using (var connection = new SqlConnection(connectionString.ConnectionString))
            {
                connection.Open();

                var parameters = new
                {
                    CustomerName = order.CustomerName,
                    OrderNumber = orderNumber.OrderNumber,
                    ProductType = order.ProductType,
                    ProductVariant = order.ProductVariant,
                    BatchCode = order.BatchCode,
                    ProductUnit = order.ProductUnit,
                    ProductUnitValue = order.ProductUnitValue,
                    ProductQuantity = order.ProductQuantity,
                    Additional = order.Additional,
                    AdditionalBatchCode = order.AdditionalBatchCode,
                    AdditionalUnit = order.AdditionalUnit,
                    AdditionalUnitValue = order.AdditionalUnitValue,
                    AdditionalQuantity = order.AdditionalQuantity,
                    ProductPrice = order.ProductPrice,
                    AdditionalProductPrice = order.AdditionalProductPrice,
                    ModePayment = order.ModePayment
                };

                connection.Execute("InsertOrder", parameters, commandType: CommandType.StoredProcedure);
            }
            DeleteProductsWithZeroQuantity();
            ALlList();
            return new JsonResult(new { success = true });



        }

        public IActionResult OnGetProductAvailability(string productType, string variant, string batchCode, string unitType, string unitValue, string alcoholPercentage)
        {
            var philippineTime = TimeZoneInfo.ConvertTime(DateTime.UtcNow, TimeZoneInfo.FindSystemTimeZoneById("Asia/Manila"));

            string query = @"
                 SELECT TOP 1 Quantity, Price 
                 FROM [dbo].[Products]
                 WHERE [Type] = @ProductType
                 AND [Name] = @Variant
                 AND [BatchCode] = @BatchCode
                 AND [Unit] = @UnitType
                 AND UnitValue = @UnitValue
                 AND (
                    (@AlcoholPercentage IS NULL AND AlcoholPercentage IS NULL) 
                    OR AlcoholPercentage = @AlcoholPercentage
                     )
                 AND (ExpirationDate IS NULL OR ExpirationDate > @CurrentDate);";

            using (var connection = new SqlConnection(connectionString.ConnectionString))
            {
                connection.Open();

                var result = connection.QuerySingleOrDefault(query, new
                {
                    ProductType = productType,
                    Variant = variant,
                    BatchCode = batchCode,
                    UnitType = unitType,
                    UnitValue = unitValue,
                    AlcoholPercentage = alcoholPercentage,
                    CurrentDate = philippineTime
                });

                if (result != null)
                {
                    return new JsonResult(new
                    {
                        availableQuantity = result.Quantity,
                        price = result.Price
                    });
                }

                return new JsonResult(new
                {
                    availableQuantity = (int?)null,
                    price = (decimal?)null
                });
            }
        }


        public IActionResult OnGetAdditionalAvailability(string additionalProduct, string batchCode, string unitType, string unitValue)
        {
            string query = @"
                    SELECT TOP 1 Quantity, Price
                    FROM [dbo].[Products]
                    WHERE [Name] = @AdditionalProduct
                    AND [BatchCode] = @BatchCode
                    AND [Unit] = @UnitType
                    AND UnitValue = @UnitValue;";

            using (var connection = new SqlConnection(connectionString.ConnectionString))
            {
                connection.Open();
                var result = connection.QuerySingleOrDefault(query, new
                {
                    AdditionalProduct = additionalProduct,
                    BatchCode = batchCode,
                    UnitType = unitType,
                    UnitValue = unitValue
                });

                if (result != null)
                {
                    return new JsonResult(new
                    {
                        availableQuantity = result.Quantity,
                        price = result.Price
                    });
                }

                return new JsonResult(new
                {
                    availableQuantity = (int?)null,
                    price = (decimal?)null
                });
            }
        }

        public IActionResult OnGetAdditionalBatchCode(string additionalProduct)
        {
            using (var connection = new SqlConnection(connectionString.ConnectionString))
            {
                connection.Open();

                var sqlQuery = @"
                  SELECT DISTINCT [BatchCode] 
                  FROM [dbo].[Products]
                  WHERE [Name] = @ProductName ";

                var additionalBatchCode = connection.Query<string>(
                    sqlQuery,
                    new { ProductName = additionalProduct },
                    commandType: CommandType.Text
                ).ToList();

                return new JsonResult(additionalBatchCode);
            }
        }

        public IActionResult OnGetAdditionalUnitTypes(string additionalProduct, string additionalBatchCode)
        {
            string query = @"
                  SELECT DISTINCT [Unit]
                  FROM [dbo].[Products]
                  WHERE [Name] = @ProductName
                  AND [BatchCode] = @BatchCode";

            using (var connection = new SqlConnection(connectionString.ConnectionString))
            {
                connection.Open();
                var unitTypes = connection.Query<string>(query, new { ProductName = additionalProduct, BatchCode = additionalBatchCode }).ToList();

                return new JsonResult(unitTypes);
            }
        }

        public IActionResult OnGetAdditionalUnitValues(string productName, string additionalBatchCode, string unitType)
        {
            string query = @"
                  SELECT DISTINCT [UnitValue]
                  FROM [dbo].[Products]
                  WHERE [Name] = @ProductName 
                  AND [BatchCode] = @BatchCode
                  AND [Unit] = @UnitType";

            using (var connection = new SqlConnection(connectionString.ConnectionString))
            {
                connection.Open();
                var unitValues = connection.Query<string>(query, new { ProductName = productName, BatchCode = additionalBatchCode, UnitType = unitType }).ToList();

                return new JsonResult(unitValues);
            }
        }
        public IActionResult OnGetCheckOrderNumber(string orderNumber)
        {
            using (var connection = new SqlConnection(connectionString.ConnectionString))
            {
                var IsDuplicate = connection.ExecuteScalar<bool>(
                    "SELECT CASE WHEN COUNT(1) > 0 THEN CAST(1 AS BIT) ELSE CAST(0 AS BIT) END FROM Sales WHERE OrderNumber = @OrderNumber",
                    new { OrderNumber = orderNumber });

                return new JsonResult(new { IsDuplicate });
            }
        }

        public IActionResult OnGetCheckPaymentName(string paymentName)
        {
            using (var connection = new SqlConnection(connectionString.ConnectionString))
            {
                var IsDuplicate = connection.ExecuteScalar<bool>(
                "SELECT CASE WHEN COUNT(1) > 0 THEN CAST(1 AS BIT) ELSE CAST(0 AS BIT) END FROM ModeOfPaymentLists WHERE MOPName = @PaymentName",
                new { PaymentName = paymentName });

                return new JsonResult(new { IsDuplicate });
            }
        }

        public JsonResult OnGetFindPaymentTypeId(int paymentTypeId)
        {
            paymentParameter = FindPaymentTypeById(paymentTypeId);
            return new JsonResult(paymentParameter);
        }

        public IActionResult OnPostDeletePaymentType(int modeOfPaymentId)
        {
            var sqlString = "DELETE FROM [dbo].[ModeOfPaymentLists] WHERE ModeOfPaymenId = @ModeOfPaymentId";

            var parameter = new { ModeOfPaymentId = modeOfPaymentId };

            connectionString.Execute(sqlString, parameter);

            ALlList();
            return Page();
        }

        public IActionResult OnPostAddPaymentType()
        {
            var checkSqlString = "SELECT COUNT(*) FROM [dbo].[ModeOfPaymentLists] WHERE MOPName = @ModeOfPaymentName";
            var checkParameter = new { ModeOfPaymentName = AddPaymentTypeParameter };

            var count = connectionString.QuerySingle<int>(checkSqlString, checkParameter);

            if (count == 0)
            {
                var sqlString = "INSERT INTO [dbo].[ModeOfPaymentLists] (MOPName) VALUES (@ModeOfPaymentName)";
                connectionString.Execute(sqlString, checkParameter);

            }
            ALlList();
            return Page();
        }



        public IActionResult OnPostUpdatePaymentType()
        {
            var sqlString = @"
                 UPDATE ModeOfPaymentLists
                 SET MOPName = @NewModeOfPaymentName
                 WHERE ModeOfPaymenId = @ModeOfPaymentId";

            var parameter = new
            {
                ModeOfPaymentId = paymentParameter.ModeOfPaymentId,
                NewModeOfPaymentName = paymentParameter.ModeOfPayments
            };

            connectionString.Execute(sqlString, parameter);

            ALlList();
            return Page();
        }


        public ModeOfPayment FindPaymentTypeById(int paymentTypeId)
        {
            var sqlString = "SELECT MOPName as ModeOfPayments, ModeOfPaymenId as ModeOfPaymentId FROM ModeOfPaymentLists WHERE ModeOfPaymenId = @PaymentTypeId";
            var parameter = new { PaymentTypeId = paymentTypeId };
            return connectionString.Query<ModeOfPayment>(sqlString, parameter).FirstOrDefault();

        }
    }
    public class ProductType
    {
        public int TypeId { get; set; }
        public string TypeName { get; set; }
    }

    public class ModeOfPayment
    {
        public int ModeOfPaymentId { get; set; }
        public string ModeOfPayments { get; set; }
    }
}
