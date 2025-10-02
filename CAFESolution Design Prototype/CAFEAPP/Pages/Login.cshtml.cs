using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
#nullable disable
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Security.Claims;
using CAFEAPP.DBContext;
using CAFEAPP.Models;

namespace CAFEAPP.Pages
{
    public class LoginModel : PageModel
    {

		private readonly LoginConnection LogCon;

		[BindProperty]
		public User LoginUser { get; set; }
		public bool IsAuthenticated { get; private set; }
		public string Message { get; set; }
		public LoginModel(LoginConnection logcon)
		{
			LogCon = logcon;
		}
		public IActionResult OnGet()
		{
			IsAuthenticated = User?.Identity?.IsAuthenticated ?? false;
			return Page();
		}
		public IActionResult OnPostLogin()
		{
			if (ModelState.IsValid)
			{
				var user = LogCon.Login(LoginUser);

				if (user != null)
				{
					var claims = new List<Claim>
					{
					new Claim(ClaimTypes.Name, user.UserName),
					};

					var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
					var authProperties = new AuthenticationProperties { };

					HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(claimsIdentity), authProperties);

					return RedirectToPage("/HomePage");
				}
				else
				{
					Message = "Invalid login attempt. Please try again.";
				}
			}

			return Page();
		}
	}
}
