using BAIS3130_Demonstration.Domain;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;

namespace BAIS3130_Demonstration.Pages
{
    [Authorize]
    public class RecordMembershipApplicationModel : PageModel
    {
        [BindProperty]
        public MembershipApplication Application { get; set; }
        [BindProperty]
        public string ConfirmationMessage { get; set; }

        public void OnPost()
        {

            Application.Approved = false; // default on create
            Application.Status = "Pending"; // default on create

            CBMS cbms = new();
            bool success = cbms.RecordMembershipApplication(Application);

            if (success)
            {
                ConfirmationMessage = "Membership application successfully submitted.";
                ModelState.Clear();
                Application = new MembershipApplication(); // reset
            }
            else
            {
                ModelState.AddModelError(string.Empty, "Something went wrong. Please try again.");
            }
        }
    }
}
