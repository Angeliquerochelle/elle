#nullable disable
using Dapper;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;
using SCC_CAFE.Classes;
using System.Data;
using System.Security.Claims;
using SCC_CAFE.Services;

namespace SCC_CAFE.Pages
{
    public class IndexModel : PageModel
    {
        private readonly SqlConnection _connection;
        private readonly IConfiguration configuration;

        private AccountCredentialsHolder accountCredentialsHolder;
        [BindProperty]
        public string RecaptchaToken { get; set; }
        [BindProperty]
        public User account { get; set; }
        public bool IsAuthenticated { get; private set; }


        public IndexModel(IConfiguration config, AccountCredentialsHolder _accountCredentialsHolder)
        {
            accountCredentialsHolder = _accountCredentialsHolder;
            _connection = new SqlConnection(config.GetConnectionString("SCCCAFE"));
            configuration = config;
        }

        public IActionResult OnGet()
        {
            IsAuthenticated = User?.Identity?.IsAuthenticated ?? false;
            return Page();
        }

        public void CheckExpirationDate()
        {
            _connection.Execute("dbo.CheckProductExpiration", commandType: CommandType.StoredProcedure);

            string updateQuery = @"
                           UPDATE [dbo].[ExpiredProducts]
                           SET [DisplayCount] = CASE 
                                      WHEN [DisplayCount] IS NULL THEN 1
                                      WHEN [DisplayCount] < 3 THEN [DisplayCount] + 1
                                      ELSE [DisplayCount] 
                                   END
                           WHERE ([DisplayCount] IS NULL OR [DisplayCount] < 3);
                           ";

            _connection.Execute(updateQuery);
        }


        public async Task<IActionResult> OnPostLogin()
        {
            
            string secretKey = configuration["RecaptchaSettigns:SecretKey"];
            bool success = await ReCaptchaService.verifyReCaptchaV2(RecaptchaToken, secretKey);

            //if (!success)
            //{
            //    return Page();
            //}
            //else
            //{
                var storeProcedure = "[dbo].[Login]";
                var parameter = new DynamicParameters();
                parameter.Add("@UserNameOrEmail", account.UserNameOrEmail, DbType.String, ParameterDirection.Input);
                parameter.Add("@Password", account.Password, DbType.String, ParameterDirection.Input);
                var user = _connection.QueryFirstOrDefault<User>(storeProcedure, parameter);

                if (user != null)
                {
                    accountCredentialsHolder.User_Id = user.User_Id;
                    accountCredentialsHolder.Role = user.Role;
                    accountCredentialsHolder.FirstName = user.FirstName;
                    accountCredentialsHolder.LastName = user.LastName;
                    accountCredentialsHolder.UserName = user.UserName;
                    accountCredentialsHolder.Email = user.Email;

                    var storeProcedureUserLogs = "[dbo].[InsertUserLogs]";
                    var parameterUserLogs = new DynamicParameters();
                    parameterUserLogs.Add("@Role", user.Role, DbType.String, ParameterDirection.Input);
                    parameterUserLogs.Add("@FirstName", user.FirstName, DbType.String, ParameterDirection.Input);
                    parameterUserLogs.Add("@LastName", user.LastName, DbType.String, ParameterDirection.Input);
                    parameterUserLogs.Add("@UserName", user.UserName, DbType.String, ParameterDirection.Input);
                    parameterUserLogs.Add("@Email", user.Email, DbType.String, ParameterDirection.Input);
                    _connection.Execute(storeProcedureUserLogs, parameterUserLogs);

                    var claims = new List<Claim>
                    {
                         new Claim(ClaimTypes.Email, user.Email),
                         new Claim(ClaimTypes.Name, user.FullName),
                         new Claim(ClaimTypes.Role, user.Role)
                    };

                    var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                    var authProperties = new AuthenticationProperties { };

                    await HttpContext.SignInAsync(
                        CookieAuthenticationDefaults.AuthenticationScheme,
                        new ClaimsPrincipal(claimsIdentity),
                        authProperties
                    );
                    CheckExpirationDate();
                    return RedirectToPage("/Dashboard");
                }
        //}



            return Page();
        }
    }
}
