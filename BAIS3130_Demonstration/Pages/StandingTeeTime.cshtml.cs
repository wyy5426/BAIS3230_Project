using BAIS3130_Demonstration.Domain;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Security.Claims;

namespace BAIS3130_Demonstration.Pages
{
    [Authorize(Roles = "ShareHolder")]
    public class StandingTeeTimeModel : PageModel
    {
        [BindProperty]
        public StandingTeeTimeRequest TeeTimeRequest { get; set; }
        public string? message { get; set; } = null;

        public void OnPost()
        {

            if (ModelState.IsValid)
            {
                CBMS TeeTimeManagementSystem = new();
                bool success = TeeTimeManagementSystem.RequestStandingTeeTime(TeeTimeRequest);
                if (success)
                {
                    message = "Your request was successfully submitted.";
                }
                else
                {
                    message = "Unable to submit your request. Please try again later.";
                }
            }
            else
            {
                message = "Error";
            }
        }
    }
}
