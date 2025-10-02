using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CAFEAPP.Pages
{
    [Authorize]
    public class UsersLogsModel : PageModel
    {
        public void OnGet()
        {
        }
    }
}
