using System.Data;
using Microsoft.Data.SqlClient;
using BAIS3130_Demonstration.Domain;

namespace BAIS3130_Demonstration.TechnicalServices
{
    public class PlayerScores
    {
        static SqlConnection DataConnectionYwang142()
        {
            SqlConnection MyDataSource = new SqlConnection(); // declaration
            MyDataSource.ConnectionString = @"Persist Security Info = False; Database = ywang142; User ID = **; Password = **; server = **;";
            return MyDataSource;
        }

        public void RecordPlayerScore(PlayerScore score)
        {
            using (SqlConnection MyDataSource = DataConnectionYwang142())
            {
                MyDataSource.Open();
                using (SqlCommand SqlCmd = new SqlCommand())
                {
                    SqlCmd.Connection = MyDataSource;
                    SqlCmd.CommandType = CommandType.StoredProcedure;
                    SqlCmd.CommandText = "InsertPlayerScore";

                    SqlCmd.Parameters.AddWithValue("@MemberID", score.MemberID);
                    SqlCmd.Parameters.AddWithValue("@DatePlayed", score.DatePlayed);
                    SqlCmd.Parameters.AddWithValue("@GolfCourse", score.GolfCourse);
                    SqlCmd.Parameters.AddWithValue("@CourseRating", score.CourseRating);
                    SqlCmd.Parameters.AddWithValue("@SlopeRating", score.SlopeRating);
                    SqlCmd.Parameters.AddWithValue("@TotalScore", score.TotalScore);
                    SqlCmd.Parameters.AddWithValue("@HoleScores", score.HoleScores);
                    SqlCmd.Parameters.AddWithValue("@TeeColour", score.TeeColour);
                    SqlCmd.Parameters.AddWithValue("@IsHomeCourse", score.IsHomeCourse);

                    SqlCmd.ExecuteNonQuery();
                }
            }
        }

        public List<PlayerScore> GetScoresByMemberID(int memberID)
        {
            List<PlayerScore> scores = new();

            using (SqlConnection MyDataSource = DataConnectionYwang142())
            {
                MyDataSource.Open();

                using (SqlCommand cmd = new SqlCommand("GetPlayerScoresByMemberID", MyDataSource))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@MemberID", memberID);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            scores.Add(new PlayerScore
                            {
                                ScoreID = (int)reader["ScoreID"],
                                MemberID = (int)reader["MemberID"],
                                DatePlayed = (DateTime)reader["DatePlayed"],
                                GolfCourse = reader["GolfCourse"].ToString(),
                                CourseRating = (decimal)reader["CourseRating"],
                                SlopeRating = (int)reader["SlopeRating"],
                                TotalScore = (int)reader["TotalScore"],
                                HoleScores = reader["HoleScores"].ToString(),
                                TeeColour = reader["TeeColour"].ToString(),
                                IsHomeCourse = (bool)reader["IsHomeCourse"]
                            });
                        }
                    }
                }
            }

            return scores;
        }


    }
}
