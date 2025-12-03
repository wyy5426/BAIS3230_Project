using BAIS3130_Demonstration.Domain;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Security.Claims;

namespace BAIS3130_Demonstration.Pages
{
    [Authorize]
    public class ReviewMembershipApplicationModel : PageModel
    {
        [BindProperty]
        public MembershipApplication Application { get; set; }
        [BindProperty]
        public string ConfirmationMessage { get; set; }


        public void OnGet(int id)
        {
            CBMS cbms = new();
            Application = cbms.GetMembershipApplicationByID(id);
        }

        public void OnPost()
        {
            CBMS cbms = new();

            // Re-fetch the application to get full data before overwriting it
            var existing = cbms.GetMembershipApplicationByID(Application.ApplicationID);

            if (existing == null)
            {
                ModelState.AddModelError(string.Empty, "Application not found.");
                return;
            }

            // Update editable fields
            existing.Status = Application.Status;
            existing.StatusComment = Application.StatusComment;
            existing.Approved = Application.Approved;

            // Set ApprovedBy if approved
            if (existing.Approved)
            {
                string email = User.Claims?.FirstOrDefault(c => c.Type == ClaimTypes.Email)?.Value;
                existing.ApprovedBy = email;
            }
            else
            {
                existing.ApprovedBy = null;
            }

            // Save the updated review
            bool result = cbms.UpdateMembershipApplicationReview(existing);

            if (result)
            {
                ConfirmationMessage = "Application updated successfully.";

                // Insert new Member if status is Accepted
                if (existing.Status == "Accepted")
                {
                    int? sponsor1ID = null;
                    int? sponsor2ID = null;

                    if (!string.IsNullOrWhiteSpace(existing.Sponsor1Name))
                    {
                        var parts = existing.Sponsor1Name.Split(' ');
                        sponsor1ID = cbms.GetMemberIDByName(parts[0], parts.Length > 1 ? parts[1] : "");
                    }

                    if (!string.IsNullOrWhiteSpace(existing.Sponsor2Name))
                    {
                        var parts = existing.Sponsor2Name.Split(' ');
                        sponsor2ID = cbms.GetMemberIDByName(parts[0], parts.Length > 1 ? parts[1] : "");
                    }

                    var newMember = new Member
                    {
                        FirstName = existing.FirstName,
                        LastName = existing.LastName,
                        MembershipType = existing.ApplicationType,
                        MembershipStatus = "Active",
                        DateOfBirth = existing.DateOfBirth,
                        PhoneNumber = existing.PhoneNumber,
                        Email = existing.Email,
                        Address = existing.Address,
                        Sponsor1ID = sponsor1ID,
                        Sponsor2ID = sponsor2ID
                    };

                    cbms.AddNewMember(newMember);
                }

                // Refresh view with updated data
                Application = cbms.GetMembershipApplicationByID(Application.ApplicationID);
            }
            else
            {
                ModelState.AddModelError(string.Empty, "Something went wrong while updating.");
            }
        }



    }
}
