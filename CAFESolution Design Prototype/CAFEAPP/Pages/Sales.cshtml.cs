using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CAFEAPP.Pages
{
    [Authorize]
    public class SalesModel : PageModel
    {
        public void OnGet()
        {
        }
    }
}
