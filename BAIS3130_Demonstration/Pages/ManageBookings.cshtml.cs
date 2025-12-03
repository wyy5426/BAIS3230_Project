using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace BAIS3130_Demonstration.Pages
{
    [Authorize(Roles = "Shareholder")]
    public class ManageBookingsModel : PageModel
    {
        public void OnGet()
        {
        }
    }
}
