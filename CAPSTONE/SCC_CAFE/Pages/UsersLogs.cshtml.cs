#nullable disable
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Dapper;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Microsoft.Data.SqlClient;
using SCC_CAFE.Services;
using SCC_CAFE.Classes;

namespace SCC_CAFE.Pages
{
    [Authorize(Roles = "Admin")]
    public class UsersLogsModel : PageModel
    {
        private readonly SqlConnection _connection;
        private NotificationDisplay _notificationDisplay;

        public UsersLogsModel(IConfiguration config, NotificationDisplay _NotificationDisplay)
        {
            _connection = new SqlConnection(config.GetConnectionString("SCCCAFE"));
            _notificationDisplay = _NotificationDisplay;
        }

        public List<UserLog> UserLogs { get; set; }
        public int TotalPages { get; set; }
        public int CurrentPage { get; set; }

        [BindProperty(SupportsGet = true)]
        public int PageNumber { get; set; } = 1; 
        public int PageSize { get; set; } = 10;

        public bool NotificationAlert { get; set; } = true;
        public List<Products> ExpiredProducts { get; set; }

        public void OnGet()
        {
            ExpiredProducts = _notificationDisplay.GetExpiredProducts();
            NotificationAlert = _notificationDisplay.CloseAlert;

            try
            {
                _connection.Open();

                string countQuery = "SELECT COUNT(*) FROM LoginRecords";
                int totalRecords = _connection.QuerySingle<int>(countQuery);

                TotalPages = (int)Math.Ceiling(totalRecords / (double)PageSize);

                string fetchQuery = @"
                SELECT * 
                FROM LoginRecords
                ORDER BY Date DESC
                OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY";

                UserLogs = _connection.Query<UserLog>(fetchQuery, new
                {
                    Offset = (PageNumber - 1) * PageSize,
                    PageSize
                }).ToList();

                CurrentPage = PageNumber;
            }
            finally
            {
                _connection.Close();
            }
        }

        public IActionResult OnPostCloseAlert()
        {

            NotificationAlert = true;
            _notificationDisplay.CloseAlert = NotificationAlert;
            return Page();
        }

        public IActionResult OnPostDeleteAll()
        {
            try
            {
                _connection.Open();

                string deleteQuery = "DELETE FROM LoginRecords";
                _connection.Execute(deleteQuery);

                return RedirectToPage("/UsersLogs");
            }
            finally
            {
                _connection.Close();
            }
        }
        public class UserLog
        {
            public int Log_Id { get; set; }
            public string Role { get; set; }
            public string FirstName { get; set; }
            public string LastName { get; set; }
            public string UserName { get; set; }
            public string Email { get; set; }
            public DateTime Date { get; set; }
        }
    }
}
