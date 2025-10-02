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
    public class ExpiredTableModel : PageModel
    {
        private readonly SqlConnection connectionString;

        public List<Products> Products { get; set; }

        public ExpiredTableModel(IConfiguration config)
        {
            connectionString = new SqlConnection(config.GetConnectionString("SCCCAFE"));

        }
        public void OnGet()
        {
            Products = connectionString.Query<Products>("GetExpiredProducts", commandType: CommandType.StoredProcedure).AsList();

        }
       
    }
}
