using BAIS3130_Demonstration.Domain;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Security.Claims;

namespace BAIS3130_Demonstration.Pages
{
    [Authorize]
    public class ViewScoresModel : PageModel
    {
        public List<PlayerScoreWithDifferential> ScoreDifferentials { get; set; } = new();
        public decimal? HandicapIndex { get; set; }

        public void OnGet()
        {
            CBMS cbms = new();
            string email = User.Claims?.FirstOrDefault(x => x.Type == ClaimTypes.Email)?.Value;
            int memberId = cbms.GetMemberIDByEmail(email);

            var scores = cbms.GetScoresByMemberID(memberId);

            ScoreDifferentials = scores.Select(s => new PlayerScoreWithDifferential
            {
                ScoreID = s.ScoreID,
                MemberID = s.MemberID,
                DatePlayed = s.DatePlayed,
                GolfCourse = s.GolfCourse,
                CourseRating = s.CourseRating,
                SlopeRating = s.SlopeRating,
                TotalScore = s.TotalScore,
                HoleScores = s.HoleScores,
                TeeColour = s.TeeColour,
                IsHomeCourse = s.IsHomeCourse,
                ScoreDifferential = CalculateDifferential(s.TotalScore, s.CourseRating, s.SlopeRating)
            })
            .OrderBy(s => s.DatePlayed)
            .ToList();

            if (ScoreDifferentials.Count >= 3)
            {
                HandicapIndex = ScoreDifferentials
                    .OrderBy(sd => sd.ScoreDifferential)
                    .Take(ScoreDifferentials.Count >= 20 ? 8 : 3)
                    .Average(sd => sd.ScoreDifferential);
            }
        }

        private decimal CalculateDifferential(int grossScore, decimal courseRating, int slopeRating)
        {
            decimal raw = (113m / slopeRating) * (grossScore - courseRating);
            return Math.Round(raw, 1, MidpointRounding.AwayFromZero);
        }

        public class PlayerScoreWithDifferential : PlayerScore
        {
            public decimal ScoreDifferential { get; set; }
        }
    }
}
