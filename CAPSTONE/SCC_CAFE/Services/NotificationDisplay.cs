using Microsoft.Data.SqlClient;
using SCC_CAFE.Classes;
using Dapper;

namespace SCC_CAFE.Services
{
    public class NotificationDisplay
    {
        private readonly SqlConnection _connection;
        public NotificationDisplay(IConfiguration config)
        {
            _connection = new SqlConnection(config.GetConnectionString("SCCCAFE"));
        }
        public bool CloseAlert { get; set; }

        public List<Products> GetExpiredProducts()
        {
            List<Products> expiredProducts = new List<Products>();
            string query = @"
                   SELECT DateAndTime, ExpirationDate, Name AS ProductName
                   FROM [dbo].[ExpiredProducts]
                   WHERE ExpirationDate < @CurrentDate 
                   AND ExpirationDate IS NOT NULL
                   AND (DisplayCount IS NULL OR DisplayCount < 3);
                   ";


           
                expiredProducts = _connection.Query<Products>(query, new { CurrentDate = DateTime.Now }).ToList();
            

            return expiredProducts;
        }
    }
}
