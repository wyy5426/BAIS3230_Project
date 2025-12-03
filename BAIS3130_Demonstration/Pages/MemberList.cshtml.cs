using BAIS3130_Demonstration.Domain;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace BAIS3130_Demonstration.Pages
{
    [Authorize(Roles = "Clerk")]
    public class MemberListModel : PageModel
    {
        public List<Member> Members { get; set; } = new();

        public void OnGet()
        {
            CBMS cbms = new();
            Members = cbms.GetAllMembers();
        }
    }
}
