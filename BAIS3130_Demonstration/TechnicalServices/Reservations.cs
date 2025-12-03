using BAIS3130_Demonstration.Domain;
using BAIS3130_Demonstration.Pages;
using Microsoft.Data.SqlClient;
using System.Data;
using static BAIS3130_Demonstration.Pages.ManageTeeTimeModel;

namespace BAIS3130_Demonstration.TechnicalServices
{
    public class Reservations
    {
        static SqlConnection DataConnectionYwang142()
        {
            SqlConnection MyDataSource = new SqlConnection(); // declaration
            MyDataSource.ConnectionString = @"Persist Security Info = False; Database = ywang142; User ID = **; Password = **; server = **;";
            return MyDataSource;
        }
        public bool BookTeeTime(Reservation requestTeeTime)
        {
            bool Success = false;

            using (SqlConnection MyDataSource = DataConnectionYwang142())
            {
                MyDataSource.Open();
                using (SqlCommand SqlCmd = new SqlCommand())
                {
                    SqlCmd.Connection = MyDataSource;
                    SqlCmd.CommandType = CommandType.StoredProcedure;
                    SqlCmd.CommandText = "BookTeeTime";

                    SqlCmd.Parameters.Add(new SqlParameter("@MemberID", SqlDbType.Int) { Value = requestTeeTime.MemberID });
                    SqlCmd.Parameters.Add(new SqlParameter("@Date", SqlDbType.Date) { Value = requestTeeTime.Date });
                    SqlCmd.Parameters.Add(new SqlParameter("@TimeSlotID", SqlDbType.Int) { Value = requestTeeTime.TimeSlotID });
                    SqlCmd.Parameters.Add(new SqlParameter("@NumberOfPlayers", SqlDbType.Int) { Value = requestTeeTime.NumberOfPlayers });
                    SqlCmd.Parameters.Add(new SqlParameter("@NumberOfCarts", SqlDbType.Int) { Value = (object)requestTeeTime.NumberOfCarts! ?? DBNull.Value });

                    SqlCmd.ExecuteNonQuery();
                    Success = true;
                }
            }

            return Success;
        }

        public List<TimeSlot> GetTimeSlots()
        {
            List<TimeSlot> timeSlots = new List<TimeSlot>();

            using (SqlConnection MyDataSource = DataConnectionYwang142())
            {
                MyDataSource.Open();
                using (SqlCommand SqlCmd = new SqlCommand())
                {
                    SqlCmd.Connection = MyDataSource;
                    SqlCmd.CommandType = CommandType.StoredProcedure;
                    SqlCmd.CommandText = "GetTimeSlots";

                    using (SqlDataReader reader = SqlCmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            TimeSlot timeSlot = new TimeSlot
                            {
                                TimeSlotID = reader.GetInt32(0),
                                Time = reader.GetTimeSpan(1)
                            };
                            timeSlots.Add(timeSlot);
                        }
                    }
                }
            }

            return timeSlots;
        }

        public List<Reservation> GetReservations(DateTime date)
        {
            List<Reservation> DailyReservations = new List<Reservation>();

            using (SqlConnection MyDataSource = DataConnectionYwang142())
            {
                MyDataSource.Open();
                using (SqlCommand SqlCmd = new SqlCommand())
                {
                    SqlCmd.Connection = MyDataSource;
                    SqlCmd.CommandType = CommandType.StoredProcedure;
                    SqlCmd.CommandText = "GetDailyReservation";

                    SqlCmd.Parameters.Add(new SqlParameter("@ReservationDate", SqlDbType.Date) { Value = date });

                    using (SqlDataReader reader = SqlCmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Reservation reservation = new Reservation
                            {
                                ReservationID = reader.GetInt32(0),
                                MemberID = reader.GetInt32(1),
                                Date = reader.GetDateTime(2),
                                TimeSlotID = reader.GetInt32(3),
                                NumberOfPlayers = reader.GetInt32(4),
                                NumberOfCarts = reader.IsDBNull(5) ? (int?)null : reader.GetInt32(5)
                            };
                            DailyReservations.Add(reservation);
                        }
                    }
                }
            }

            return DailyReservations;
        }

        public int GetTimeSlotIDByTime(TimeSpan inputTime)
        {
            int timeSlotID = 0;

            using (SqlConnection MyDataSource = DataConnectionYwang142())
            {
                MyDataSource.Open();
                using (SqlCommand SqlCmd = new SqlCommand())
                {
                    SqlCmd.Connection = MyDataSource;
                    SqlCmd.CommandType = CommandType.StoredProcedure;
                    SqlCmd.CommandText = "GetTimeSlotID";

                    // Add input parameter
                    SqlCmd.Parameters.Add(new SqlParameter("@InputTime", SqlDbType.Time)
                    {
                        Value = inputTime
                    });

                    // Add output parameter
                    SqlParameter outputParam = new SqlParameter("@TimeSlotID", SqlDbType.Int)
                    {
                        Direction = ParameterDirection.Output
                    };
                    SqlCmd.Parameters.Add(outputParam);

                    // Execute the command
                    SqlCmd.ExecuteNonQuery();

                    // Retrieve the output parameter value
                    if (outputParam.Value != DBNull.Value)
                    {
                        timeSlotID = (int)outputParam.Value;
                    }
                }
            }

            return timeSlotID;
        }

        public List<Reservation> GetReservationsByMemberID(int memberID)
        {
            List<Reservation> reservations = new();

            using (SqlConnection conn = DataConnectionYwang142())
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("GetReservationsByMemberID", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@MemberID", memberID);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            reservations.Add(new Reservation
                            {
                                ReservationID = (int)reader["ReservationID"],
                                MemberID = (int)reader["MemberID"],
                                Date = (DateTime)reader["Date"],
                                TimeSlotID = (int)reader["TimeSlotID"],
                                NumberOfPlayers = (int)reader["NumberOfPlayers"],
                                NumberOfCarts = reader["NumberOfCarts"] != DBNull.Value ? (int?)reader["NumberOfCarts"] : null,
                                CheckIn = reader["CheckIn"] != DBNull.Value && (bool)reader["CheckIn"]
                            });
                        }
                    }
                }
            }

            return reservations;
        }

        public void UpdateReservationGroup(ReservationEditModel model)
        {
            using (SqlConnection conn = DataConnectionYwang142())
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("UpdateReservationGroup", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@MemberID", model.MemberID);
                    cmd.Parameters.AddWithValue("@Date", model.Date);
                    cmd.Parameters.AddWithValue("@StartTimeSlotID", model.StartTimeSlotID);
                    cmd.Parameters.AddWithValue("@EndTimeSlotID", model.EndTimeSlotID);
                    cmd.Parameters.AddWithValue("@NumberOfPlayers", model.NumberOfPlayers);
                    cmd.Parameters.AddWithValue("@NumberOfCarts", model.NumberOfCarts);
                    cmd.ExecuteNonQuery();
                }
            }
        }


        public void CancelReservationGroup(ReservationEditModel model)
        {
            using (SqlConnection conn = DataConnectionYwang142())
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("CancelReservationGroup", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@MemberID", model.MemberID);
                    cmd.Parameters.AddWithValue("@Date", model.Date);
                    cmd.ExecuteNonQuery();
                }
            }
        }
        public void MarkCheckedIn(int memberID, DateTime date)
        {
            using (SqlConnection conn = DataConnectionYwang142())
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("MarkReservationCheckedIn", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@MemberID", memberID);
                    cmd.Parameters.AddWithValue("@Date", date);
                    cmd.ExecuteNonQuery();
                }
            }
        }





    }
}

