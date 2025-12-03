using BAIS3130_Demonstration.Domain;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Security.Claims;

namespace BAIS3130_Demonstration.Pages.Admin
{
    [Authorize]
    public class IndexModel : PageModel
    {
        public string MemberLevel { get; set; } = string.Empty;
        public Member? MemberInfo { get; set; }

        public void OnGet()
        {
            var role = User.Claims?.FirstOrDefault(x => x.Type == System.Security.Claims.ClaimTypes.Role)?.Value;

            switch (role)
            {
                case "ShareHolder":
                case "Associate":
                    MemberLevel = "Gold";
                    break;
                case "ShareHolderSpouse":
                case "AssociateSpouse":
                    MemberLevel = "Silver";
                    break;
                case "PeeWee":
                case "Junior":
                case "Intermediate":
                    MemberLevel = "Bronze";
                    break;
            }

            string MemberEmail = User.Claims?.FirstOrDefault(x => x.Type == ClaimTypes.Email)?.Value;

            if (!string.IsNullOrEmpty(MemberEmail))
            {
                CBMS cbms = new();
                MemberInfo = cbms.GetMemberByEmail(MemberEmail);
            }
        }
    }
}
