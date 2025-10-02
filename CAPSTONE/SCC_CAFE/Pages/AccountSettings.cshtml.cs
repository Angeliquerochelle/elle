#nullable disable
using MailKit.Net.Smtp;
using MimeKit;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;
using SCC_CAFE.Classes;
using SCC_CAFE.Services;
using Dapper;
using System.Data;

namespace SCC_CAFE.Pages
{
    [Authorize(Roles = "Admin")]
    public class AccountSettingsModel : PageModel
    {
        private readonly SqlConnection _connection;
        private AccountCredentialsHolder accountCredentialsHolder;
        private NotificationDisplay _notificationDisplay;

        [BindProperty]
        public User account {  get; set; } = new User();

        [BindProperty]
        public User adminAccount { get; set; } = new User();

        public bool NotificationAlert { get; set; } = true;
        public List<Products> ExpiredProducts { get; set; }

        public List<User> users { get; set; }
        public AccountSettingsModel(IConfiguration config, AccountCredentialsHolder _accountCredentialsHolder, NotificationDisplay _NotificationDisplay) 
        {
            accountCredentialsHolder = _accountCredentialsHolder;
            _connection = new SqlConnection(config.GetConnectionString("SCCCAFE"));
            _notificationDisplay = _NotificationDisplay;
        }
        public IActionResult OnGet()
        {
            AdminAccount();
            UserList();

            ExpiredProducts = _notificationDisplay.GetExpiredProducts();
            NotificationAlert = _notificationDisplay.CloseAlert;

            return Page();
        }

        public IActionResult OnPostCloseAlert()
        {

            NotificationAlert = true;
            _notificationDisplay.CloseAlert = NotificationAlert;
            return Page();
        }

        public void AdminAccount()
        {
            adminAccount.User_Id = accountCredentialsHolder.User_Id;
            adminAccount.UserName = accountCredentialsHolder.UserName;
            adminAccount.Email = accountCredentialsHolder.Email;
        }
        public IActionResult OnPostNewStaffUserAccount()
        {
            try
            {
                _connection.Open();

                string insertUserQuery = @"
                INSERT INTO Users (UserName, FirstName, LastName, Email, Password)
                VALUES (@UserName, @FirstName, @LastName, @Email, @Password);
                SELECT CAST(SCOPE_IDENTITY() as int);";

                int newUserId = _connection.QuerySingle<int>(insertUserQuery, account);

                string getRoleIdQuery = "SELECT Role_Id FROM Roles WHERE Role_Name = 'Staff';";
                int staffRoleId = _connection.QuerySingle<int>(getRoleIdQuery);

                string insertUserRoleQuery = @"
                INSERT INTO UserRoles (User_Id, Role_Id)
                VALUES (@UserId, @RoleId);";
                _connection.Execute(insertUserRoleQuery, new { UserId = newUserId, RoleId = staffRoleId });

            }
            finally
            {
                _connection.Close();
            }
            AdminAccount();
            UserList();
            return Page();
        }
        public List<User> UserList()
        {
            try
            {
               
                _connection.Open();

                string query = @"
                       SELECT u.User_Id, u.UserName, u.FirstName, u.LastName, u.Email, u.Password, r.Role_Name as Role 
                       FROM Users u
                       INNER JOIN UserRoles ur ON u.User_Id = ur.User_Id
                       INNER JOIN Roles r ON ur.Role_Id = r.Role_Id
                       WHERE r.Role_Name != 'Admin'";
                users = _connection.Query<User>(query).ToList();
            }
           
            finally
            {
                _connection.Close();
            }

            return users;
        }
        public IActionResult OnPostUpdateUserInfo()
        {
            try
            {
                _connection.Open();

                string storedProcedureName = "UpdateUserInfo";

                var parameters = new
                {
                    User_Id = account.User_Id,
                    FirstName = account.FirstName,
                    LastName = account.LastName,
                    UserName = account.UserName,
                    Email = account.Email,
                    Password = account.Password
                };

                _connection.Execute(storedProcedureName, parameters, commandType: CommandType.StoredProcedure);

            }
            finally
            {
                _connection.Close();
            }
            AdminAccount();
            UserList();
            return Page();
        }

        public JsonResult OnGetFindAdminAccountById(int user_Id)
        {
            adminAccount = FindAdminAccById(user_Id);
            return new JsonResult(adminAccount);
        }

        public User FindAdminAccById(int user_Id)
        {
            var storedProcedure = "[dbo].[FindAccountById]";
            var parameter = new { User_Id = user_Id };
            return _connection.Query<User>(storedProcedure, parameter).FirstOrDefault();

        }

        public JsonResult OnGetFindStaffAccountById(int user_Id)
        {
            account = FindStaffAccById(user_Id);
            return new JsonResult(account);
        }

        public User FindStaffAccById(int user_Id)
        {
            var storedProcedure = "[dbo].[FindAccountById]";
            var parameter = new { User_Id = user_Id };
            return _connection.Query<User>(storedProcedure, parameter).FirstOrDefault();

        }
        public IActionResult OnGetDeleteUser(int User_Id)
        {
            try
            {
                _connection.Open();

                string query = @"
                                DELETE FROM UserRoles WHERE User_Id = @UserId;
                                DELETE FROM Users WHERE User_Id = @UserId;";

                int rowsAffected = _connection.Execute(query, new { UserId = User_Id });

               
            }
            
            finally
            {
                _connection.Close();
            }
            AdminAccount();
            UserList();
            return Page();
        }

        private string GenerateVerificationCode()
        {
            var random = new Random();
            var verificationCode = random.Next(100000, 999999).ToString(); 
            return verificationCode;
        }

        public async Task<JsonResult> OnGetSendVerificationEmail(string newEmail)
        {
            var emailService = HttpContext.RequestServices.GetService<EmailService>();

            var verificationCode = GenerateVerificationCode();

            var subject = "Verification Code for Email Change";
            var body = $@"
                <p>We received a request to change the Gmail account associated with your admin account at Southern Christian College Center For Agricultural And Farmland Entrepreneurship.</p>
                <p>Please use the following verification code to complete the Gmail change process:</p>
                <h3>{verificationCode}</h3>
                <p>If you did not request this change, please disregard this email.</p>
                <p>Best regards,</p>
                <p>Southern Christian College Center For Agricultural And Farmland Entrepreneurship Team</p>";

            await emailService.SendEmailAsync(newEmail, subject, body);

            HttpContext.Session.SetString("VerificationCode", verificationCode);

            return new JsonResult(new { message = "Verification code has been sent to your email." });
        }

        public IActionResult OnGetValidateVerificationCode(string enteredCode)
        {
            var storedCode = HttpContext.Session.GetString("VerificationCode");

            if (storedCode == enteredCode)
            {
                return new JsonResult(new { message = "Email verified successfully!" });
            }
            else
            {
                Response.StatusCode = 400; 
                return new JsonResult(new { message = "Invalid verification code. Please try again." });
            }
        }

        public async Task<IActionResult> OnPostUpdateAdminInfoAsync()
        {

            var parameters = new DynamicParameters();
            parameters.Add("@User_Id", adminAccount.User_Id);
            parameters.Add("@FirstName", adminAccount.FirstName);
            parameters.Add("@LastName", adminAccount.LastName);
            parameters.Add("@UserName", adminAccount.UserName);
            parameters.Add("@Email", adminAccount.Email);
            parameters.Add("@Password", adminAccount.Password);

            string storedProcedure = "UpdateAdminInfo";

            try
            {
                await _connection.ExecuteAsync(storedProcedure, parameters, commandType: CommandType.StoredProcedure);
                TempData["SuccessMessage"] = "Admin information updated successfully.";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"An error occurred: {ex.Message}";
            }
            adminAccount = FindAdminAccById(adminAccount.User_Id);
            UserList();
            return Page();
        }


    }
}
