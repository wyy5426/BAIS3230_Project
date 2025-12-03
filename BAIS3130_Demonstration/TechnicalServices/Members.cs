using BAIS3130_Demonstration.Domain;
using Microsoft.Data.SqlClient;
using System.Data;

namespace BAIS3130_Demonstration.TechnicalServices
{
    public class Members
    {
        static SqlConnection DataConnectionYwang142()
        {
            SqlConnection MyDataSource = new SqlConnection(); // declaration
            MyDataSource.ConnectionString = @"Persist Security Info = False; Database = ywang142; User ID = **; Password = **; server = **;";
            return MyDataSource;
        }

        public string GetMemberFullName(int memberID)
        {
            string fullName = string.Empty;

            using (SqlConnection MyDataSource = DataConnectionYwang142())
            {
                MyDataSource.Open();
                using (SqlCommand SqlCmd = new SqlCommand())
                {
                    SqlCmd.Connection = MyDataSource;
                    SqlCmd.CommandType = CommandType.StoredProcedure;
                    SqlCmd.CommandText = "GetMemberNameByID";

                    // Add the parameter for the stored procedure
                    SqlCmd.Parameters.AddWithValue("@MemberID", memberID);

                    // ExecuteScalar since we are expecting a single value
                    object result = SqlCmd.ExecuteScalar();

                    if (result != null && result != DBNull.Value)
                    {
                        fullName = result.ToString();
                    }
                }
            }

            return fullName;
        }
        public int GetMemberIDByEmail(string email)
        {
            int memberID = 0;

            using (SqlConnection MyDataSource = DataConnectionYwang142())
            {
                MyDataSource.Open();
                using (SqlCommand SqlCmd = new SqlCommand())
                {
                    SqlCmd.Connection = MyDataSource;
                    SqlCmd.CommandType = CommandType.StoredProcedure;
                    SqlCmd.CommandText = "GetMemberIDByEmail";

                    // Add the parameter for the stored procedure
                    SqlCmd.Parameters.AddWithValue("@Email", email);

                    // ExecuteReader since we are expecting a result set
                    using (SqlDataReader reader = SqlCmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            memberID = (int)reader["MemberID"];
                        }
                    }
                }
            }

            return memberID;
        }

        public Member? GetMemberByEmail(string email)
        {
            Member? member = null;

            using (SqlConnection MyDataSource = DataConnectionYwang142())
            {
                MyDataSource.Open();

                using (SqlCommand SqlCmd = new SqlCommand("GetMemberByEmail", MyDataSource))
                {
                    SqlCmd.CommandType = CommandType.StoredProcedure;
                    SqlCmd.Parameters.AddWithValue("@Email", email);

                    using (SqlDataReader reader = SqlCmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            member = new Member
                            {
                                MemberID = (int)reader["MemberID"],
                                FirstName = reader["FirstName"].ToString(),
                                LastName = reader["LastName"].ToString(),
                                DateOfBirth = reader["DateOfBirth"] as DateTime?,
                                PhoneNumber = reader["PhoneNumber"]?.ToString(),
                                Email = reader["Email"]?.ToString(),
                                Address = reader["Address"]?.ToString(),
                                MembershipType = reader["MembershipType"]?.ToString(),
                                MembershipStatus = reader["MembershipStatus"]?.ToString()
                            };
                        }
                    }
                }
            }

            return member;
        }

        public List<Member> GetAllMembers()
        {
            List<Member> members = new();

            using (SqlConnection MyDataSource = DataConnectionYwang142())
            {
                MyDataSource.Open();
                using (SqlCommand cmd = new SqlCommand("GetAllMembersForClerk", MyDataSource))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            members.Add(new Member
                            {
                                FirstName = reader["FirstName"].ToString(),
                                LastName = reader["LastName"].ToString(),
                                MembershipType = reader["MembershipType"].ToString(),
                                MembershipStatus = reader["MembershipStatus"].ToString(),
                                DateOfBirth = reader["DateOfBirth"] as DateTime?,
                                PhoneNumber = reader["PhoneNumber"].ToString(),
                                Email = reader["Email"].ToString(),
                                Address = reader["Address"].ToString(),
                                Sponsor1ID = reader["Sponsor1ID"] as int?,
                                Sponsor2ID = reader["Sponsor2ID"] as int?
                            });
                        }
                    }
                }
            }

            return members;
        }

        public bool InsertMember(Member member)
        {
            using (SqlConnection MyDataSource = DataConnectionYwang142())
            {
                MyDataSource.Open();

                using (SqlCommand cmd = new SqlCommand("InsertMemberFromApplication", MyDataSource))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@FirstName", member.FirstName);
                    cmd.Parameters.AddWithValue("@LastName", member.LastName);
                    cmd.Parameters.AddWithValue("@MembershipType", member.MembershipType);
                    cmd.Parameters.AddWithValue("@MembershipStatus", member.MembershipStatus);
                    cmd.Parameters.AddWithValue("@DateOfBirth", (object?)member.DateOfBirth ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@PhoneNumber", (object?)member.PhoneNumber ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Email", (object?)member.Email ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Address", (object?)member.Address ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Sponsor1ID", (object?)member.Sponsor1ID ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Sponsor2ID", (object?)member.Sponsor2ID ?? DBNull.Value);

                    cmd.ExecuteNonQuery();
                }
            }

            return true;
        }

        public int? GetMemberIDByName(string firstName, string lastName)
        {
            int? memberID = null;

            using (SqlConnection MyDataSource = DataConnectionYwang142())
            {
                MyDataSource.Open();

                using (SqlCommand cmd = new SqlCommand("GetMemberIDByFullName", MyDataSource))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@FirstName", firstName);
                    cmd.Parameters.AddWithValue("@LastName", lastName);

                    object result = cmd.ExecuteScalar();

                    if (result != null && result != DBNull.Value)
                    {
                        memberID = Convert.ToInt32(result);
                    }
                }
            }

            return memberID;
        }



    }
}
