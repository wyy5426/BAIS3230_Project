namespace BAIS3130_Demonstration.Domain
{
    public class PlayerScore
    {
        public int ScoreID { get; set; }
        public int MemberID { get; set; }
        public DateTime DatePlayed { get; set; }
        public string GolfCourse { get; set; }
        public decimal CourseRating { get; set; }
        public int SlopeRating { get; set; }
        public int TotalScore { get; set; }
        public string HoleScores { get; set; } // e.g., "5,4,3,6,4,..."
        public string TeeColour { get; set; }  // Red, White, Blue
        public bool IsHomeCourse { get; set; }
    }
}
