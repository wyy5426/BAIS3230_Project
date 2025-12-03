using BAIS3130_Demonstration.Domain;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Security.Claims;

namespace BAIS3130_Demonstration.Pages
{
    public class CancelStandingTeeTimeRequestModel : PageModel
    {
        public StandingTeeTimeRequest? StandingRequest { get; set; }
        public string? ConfirmationMessage { get; set; }

        public void OnGet()
        {
            CBMS cbms = new();
            string? email = User.Claims?.FirstOrDefault(c => c.Type == ClaimTypes.Email)?.Value;
            int memberID = cbms.GetMemberIDByEmail(email);

            StandingRequest = cbms.GetStandingTeeTimeRequestByMemberID(memberID);
        }

        public void OnPost()
        {
            CBMS cbms = new();
            string? email = User.Claims?.FirstOrDefault(c => c.Type == ClaimTypes.Email)?.Value;
            int memberID = cbms.GetMemberIDByEmail(email);

            cbms.CancelStandingTeeTimeRequest(memberID);

            StandingRequest = null;
            ConfirmationMessage = "Your standing tee time request has been canceled.";
        }
    }
}
