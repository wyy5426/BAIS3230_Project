using BAIS3130_Demonstration.Domain;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.IdentityModel.Tokens;
using BAIS3130_Demonstration.TechnicalServices;

namespace BAIS3130_Demonstration.Pages
{
    [Authorize]
    public class RecordPlayerScoreModel : PageModel
    {
        private readonly IHttpContextAccessor _http;
        public RecordPlayerScoreModel(IHttpContextAccessor http)
        {
            _http = http;
        }
        [BindProperty]
        public List<int> HoleScores { get; set; } = new();

        [BindProperty]
        public PlayerScore Score { get; set; }
        [BindProperty]
        public string ConfirmationMessage { get; set; }

        public void OnPost()
        {
            CBMS TeeTimeManagementSystem = new CBMS();

            if (!ModelState.IsValid || HoleScores.Count != 18)
            {
                ModelState.AddModelError(string.Empty, "Please enter a score for all 18 holes.");
            }

            // Retrieve MemberID from claims
            string MemberEmail = User.Claims?.FirstOrDefault(x => x.Type == ClaimTypes.Email)?.Value;
            int memberId = TeeTimeManagementSystem.GetMemberIDByEmail(MemberEmail);
            Score.MemberID = memberId;

            // Convert hole scores and calculate total
            Score.HoleScores = string.Join(",", HoleScores);
            Score.TotalScore = HoleScores.Sum();

            CBMS cbms = new();
            bool success = cbms.RecordPlayerScore(Score);

            if (success)
            {
                ConfirmationMessage = "Player score successfully recorded.";
                ModelState.Clear();
                HoleScores = new List<int>();
                Score = new PlayerScore();
            }
            else
            {
                ModelState.AddModelError(string.Empty, "Something went wrong. Please try again.");
            }

        }

    }
}
