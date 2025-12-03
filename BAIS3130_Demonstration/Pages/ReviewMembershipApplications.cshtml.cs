using BAIS3130_Demonstration.Domain;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace BAIS3130_Demonstration.Pages
{
    [Authorize]
    public class ReviewMembershipApplicationsModel : PageModel
    {
        [BindProperty]
        public List<MembershipApplication> Applications { get; set; }

        public void OnGet()
        {
            CBMS cbms = new();
            Applications = cbms.GetMembershipApplicationsForReview();
        }
    }
}
