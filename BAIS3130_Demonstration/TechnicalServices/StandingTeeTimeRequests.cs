using BAIS3130_Demonstration.Domain;
using Microsoft.Data.SqlClient;
using System.Data;

namespace BAIS3130_Demonstration.TechnicalServices
{
    public class StandingTeeTimeRequests
    {
        static SqlConnection DataConnectionYwang142()
        {
            SqlConnection MyDataSource = new SqlConnection(); // declaration
            MyDataSource.ConnectionString = @"Persist Security Info = False; Database = ywang142; User ID = **; Password = **; server = **;";
            return MyDataSource;
        }

        public StandingTeeTimeRequest? GetStandingTeeTimeRequestByMemberID(int memberID)
        {
            StandingTeeTimeRequest? request = null;

            using (SqlConnection MyDataSource = DataConnectionYwang142())
            {
                MyDataSource.Open();
                using (SqlCommand SqlCmd = new SqlCommand("GetStandingTeeTimeRequestByMemberID", MyDataSource))
                {
                    SqlCmd.CommandType = CommandType.StoredProcedure;
                    SqlCmd.Parameters.AddWithValue("@MemberID", memberID);

                    using (SqlDataReader reader = SqlCmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            request = new StandingTeeTimeRequest
                            {
                                MemberID = (int)reader["MemberID"],
                                ShareHolderName = reader["ShareHolderName"].ToString(),
                                RequestedDayOfWeek = reader["RequestedDayOfWeek"].ToString(),
                                RequestedTeeTime = (TimeSpan)reader["RequestedTeeTime"],
                                RequestedStartDate = (DateTime)reader["RequestedStartDate"],
                                RequestedEndDate = (DateTime)reader["RequestedEndDate"],
                                MemberNumber1 = reader["MemberNumber1"] as int?,
                                MemberName1 = reader["MemberName1"].ToString(),
                                MemberNumber2 = reader["MemberNumber2"] as int?,
                                MemberName2 = reader["MemberName2"].ToString(),
                                MemberNumber3 = reader["MemberNumber3"] as int?,
                                MemberName3 = reader["MemberName3"].ToString(),
                                PriorityNumber = reader["PriorityNumber"] as int?,
                                ApprovedTeeTime = reader["ApprovedTeeTime"] as TimeSpan?,
                                ApprovedBy = reader["ApprovedBy"]?.ToString(),
                                ApprovedDate = reader["ApprovedDate"] as DateTime?
                            };
                        }
                    }
                }
            }

            return request;
        }


        public void CancelStandingTeeTimeRequest(int memberID)
        {
            using (SqlConnection MyDataSource = DataConnectionYwang142())
            {
                MyDataSource.Open();
                using (SqlCommand SqlCmd = new SqlCommand("CancelStandingTeeTimeRequest", MyDataSource))
                {
                    SqlCmd.CommandType = CommandType.StoredProcedure;
                    SqlCmd.Parameters.AddWithValue("@MemberID", memberID);
                    SqlCmd.ExecuteNonQuery();
                }
            }
        }

        public bool RequestStandingTeeTime(StandingTeeTimeRequest request)
        {
            bool Success = false;

            using (SqlConnection MyDataSource = DataConnectionYwang142())
            {
                MyDataSource.Open();
                using (SqlCommand SqlCmd = new SqlCommand())
                {
                    SqlCmd.Connection = MyDataSource;
                    SqlCmd.CommandType = CommandType.StoredProcedure;
                    SqlCmd.CommandText = "RequestStandingTeeTime";

                    SqlCmd.Parameters.Add(new SqlParameter("@MemberID", SqlDbType.Int) { Value = request.MemberID });
                    SqlCmd.Parameters.Add(new SqlParameter("@ShareHolderName", SqlDbType.Char) { Value = request.ShareHolderName });
                    SqlCmd.Parameters.Add(new SqlParameter("@RequestedDayOfWeek", SqlDbType.Char) { Value = request.RequestedDayOfWeek });
                    SqlCmd.Parameters.Add(new SqlParameter("@RequestedTeeTime", SqlDbType.Time) { Value = request.RequestedTeeTime });
                    SqlCmd.Parameters.Add(new SqlParameter("@RequestedStartDate", SqlDbType.Date) { Value = request.RequestedStartDate });
                    SqlCmd.Parameters.Add(new SqlParameter("@RequestedEndDate", SqlDbType.Date) { Value = request.RequestedEndDate });
                    SqlCmd.Parameters.Add(new SqlParameter("@MemberNumber1", SqlDbType.Int) { Value = request.MemberNumber1 });
                    SqlCmd.Parameters.Add(new SqlParameter("@MemberName1", SqlDbType.Char) { Value = request.MemberName1 });
                    SqlCmd.Parameters.Add(new SqlParameter("@MemberNumber2", SqlDbType.Int) { Value = request.MemberNumber2 });
                    SqlCmd.Parameters.Add(new SqlParameter("@MemberName2", SqlDbType.Char) { Value = request.MemberName2 });
                    SqlCmd.Parameters.Add(new SqlParameter("@MemberNumber3", SqlDbType.Int) { Value = request.MemberNumber3 });
                    SqlCmd.Parameters.Add(new SqlParameter("@MemberName3", SqlDbType.Char) { Value = request.MemberName3 });
                    SqlCmd.Parameters.Add(new SqlParameter("@PriorityNumber", SqlDbType.Int) { Value = (object)request.PriorityNumber! ?? DBNull.Value });
                    SqlCmd.Parameters.Add(new SqlParameter("@ApprovedTeeTime", SqlDbType.Time) { Value = (object)request.ApprovedTeeTime! ?? DBNull.Value });
                    SqlCmd.Parameters.Add(new SqlParameter("@ApprovedBy", SqlDbType.Char) { Value = (object)request.ApprovedBy! ?? DBNull.Value });
                    SqlCmd.Parameters.Add(new SqlParameter("@ApprovedDate", SqlDbType.Date) { Value = (object)request.ApprovedDate! ?? DBNull.Value });

                    SqlCmd.ExecuteNonQuery();
                    Success = true;
                }
            }
            return Success;
        }
    }
}
