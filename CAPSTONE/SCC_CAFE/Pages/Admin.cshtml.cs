#nullable disable
using Dapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using System;
using System.Data;
using System.Threading.Tasks;
using System.Net;
using System.Net.Mail;
using SCC_CAFE.Classes;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;
using SCC_CAFE.Services;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication;
using System.Security.Claims;
using DocumentFormat.OpenXml.Spreadsheet;

namespace SCC_CAFE.Pages
{
    public class AdminModel : PageModel
    {
        private readonly SqlConnection _connection;
        private AdminEmailHolder adminEmailHolder;
        private readonly IConfiguration configuration;

        private AccountCredentialsHolder accountCredentialsHolder;

        [BindProperty]
        public string RecaptchaToken { get; set; }
        [BindProperty]
        public User account { get; set; }
        public bool IsAuthenticated { get; private set; }

        [BindProperty]
        public string Password { get; set; }
        [BindProperty]
        public string SecondPassword { get; set; }


        public AdminModel(IConfiguration config, AccountCredentialsHolder _accountCredentialsHolder, AdminEmailHolder _adminEmailHolder)
        {
            accountCredentialsHolder = _accountCredentialsHolder;
            adminEmailHolder = _adminEmailHolder;
            _connection = new SqlConnection(config.GetConnectionString("SCCCAFE"));
            configuration = config;
        }

        public IActionResult OnGet()
        {
            GetEmail();
            IsAuthenticated = User?.Identity?.IsAuthenticated ?? false;
            return Page();
        }
       
        public User GetEmail() {
            var storedProcedure = "[dbo].[GetAdminEmail]";
            var user = _connection.Query<User>(storedProcedure).FirstOrDefault();
            if (user == null)
            {
                return new User { Email = string.Empty }; 
            }
            adminEmailHolder.Email = user.Email;

            return user;
        }

        public async Task<IActionResult> OnPostLogin()
        {
            string secretKey = configuration["RecaptchaSettigns:SecretKey"];
            bool success = await ReCaptchaService.verifyReCaptchaV2(RecaptchaToken, secretKey);

            if (!success)
            {
                return Page();
            }
            else
            {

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

              await  HttpContext.SignInAsync(
                    CookieAuthenticationDefaults.AuthenticationScheme,
                    new ClaimsPrincipal(claimsIdentity),
                    authProperties
                );

                return RedirectToPage("/Dashboard");
            }

            }

            return Page();
        }
        private string GenerateVerificationCode()
        {
            var random = new Random();
            var verificationCode = random.Next(100000, 999999).ToString();
            return verificationCode;
        }

        public async Task<JsonResult> OnGetSendVerificationEmail()
        {
            var registeredEmail = adminEmailHolder.Email;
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

           
            await emailService.SendEmailAsync(registeredEmail, subject, body);

            
            HttpContext.Session.SetString("VerificationCode", verificationCode);

            return new JsonResult(new { message = "Verification code has been sent to your email." });
        }
        public IActionResult OnPostReserPassword()
        {
            if(Password == SecondPassword)
            {
                var storeProcedure = "[dbo].[ResetPassword]";
                var parameter = new DynamicParameters();
                parameter.Add("@Password", Password, DbType.String, ParameterDirection.Input);
                parameter.Add("@Email", adminEmailHolder.Email, DbType.String, ParameterDirection.Input);
                _connection.Execute(storeProcedure, parameter);
                return RedirectToPage("/Index");
            }
            return RedirectToPage("/Index");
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
    }


}