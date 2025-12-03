using BAIS3130_Demonstration.Domain;
using Microsoft.Data.SqlClient;
using System.Data;

namespace BAIS3130_Demonstration.TechnicalServices
{
    public class MembershipApplications
    {
        static SqlConnection DataConnectionYwang142()
        {
            SqlConnection MyDataSource = new SqlConnection(); // declaration
            MyDataSource.ConnectionString = @"Persist Security Info = False; Database = ywang142; User ID = **; Password = **; server = **;";
            return MyDataSource;
        }

        public void RecordMembershipApplication(MembershipApplication application)
        {
            using (SqlConnection MyDataSource = DataConnectionYwang142())
            {
                MyDataSource.Open();
                using (SqlCommand SqlCmd = new SqlCommand())
                {
                    SqlCmd.Connection = MyDataSource;
                    SqlCmd.CommandType = CommandType.StoredProcedure;
                    SqlCmd.CommandText = "InsertMembershipApplication";

                    SqlCmd.Parameters.AddWithValue("@FirstName", application.FirstName);
                    SqlCmd.Parameters.AddWithValue("@LastName", application.LastName);
                    SqlCmd.Parameters.AddWithValue("@DateOfBirth", application.DateOfBirth);
                    SqlCmd.Parameters.AddWithValue("@PhoneNumber", application.PhoneNumber ?? (object)DBNull.Value);
                    SqlCmd.Parameters.AddWithValue("@Email", application.Email ?? (object)DBNull.Value);
                    SqlCmd.Parameters.AddWithValue("@Address", application.Address ?? (object)DBNull.Value);
                    SqlCmd.Parameters.AddWithValue("@PostalCode", application.PostalCode ?? (object)DBNull.Value);
                    SqlCmd.Parameters.AddWithValue("@Occupation", application.Occupation ?? (object)DBNull.Value);
                    SqlCmd.Parameters.AddWithValue("@ApplicationType", application.ApplicationType);
                    SqlCmd.Parameters.AddWithValue("@Sponsor1Name", application.Sponsor1Name);
                    SqlCmd.Parameters.AddWithValue("@Sponsor1SignatureDate", application.Sponsor1SignatureDate);
                    SqlCmd.Parameters.AddWithValue("@Sponsor2Name", application.Sponsor2Name);
                    SqlCmd.Parameters.AddWithValue("@Sponsor2SignatureDate", application.Sponsor2SignatureDate);
                    SqlCmd.Parameters.AddWithValue("@Status", application.Status);
                    SqlCmd.Parameters.AddWithValue("@StatusComment", application.StatusComment ?? (object)DBNull.Value);
                    SqlCmd.Parameters.AddWithValue("@Approved", application.Approved);

                    SqlCmd.ExecuteNonQuery();
                }
            }
        }

        public List<MembershipApplication> GetMembershipApplicationsForReview()
        {
            List<MembershipApplication> applications = new();

            using (SqlConnection MyDataSource = DataConnectionYwang142())
            {
                MyDataSource.Open();
                using (SqlCommand SqlCmd = new SqlCommand("GetAllMembershipApplicationsForReview", MyDataSource))
                {
                    SqlCmd.CommandType = CommandType.StoredProcedure;

                    using (SqlDataReader reader = SqlCmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string[] fullName = reader["ApplicantName"].ToString().Split(' ');

                            applications.Add(new MembershipApplication
                            {
                                ApplicationID = (int)reader["ApplicationID"],
                                FirstName = fullName[0],
                                LastName = fullName.Length > 1 ? fullName[1] : "",
                                ApplicationDate = (DateTime)reader["ApplicationDate"],
                                ApprovedBy = reader["ApprovedBy"] as string,
                                Status = reader["Status"].ToString()
                            });
                        }
                    }
                }
            }

            return applications;
        }


        public MembershipApplication GetMembershipApplicationByID(int applicationID)
        {
            MembershipApplication application = null;

            using (SqlConnection MyDataSource = DataConnectionYwang142())
            {
                MyDataSource.Open();
                using (SqlCommand SqlCmd = new SqlCommand("GetMembershipApplicationByID", MyDataSource))
                {
                    SqlCmd.CommandType = CommandType.StoredProcedure;
                    SqlCmd.Parameters.AddWithValue("@ApplicationID", applicationID);

                    using (SqlDataReader reader = SqlCmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            application = new MembershipApplication
                            {
                                ApplicationID = (int)reader["ApplicationID"],
                                FirstName = reader["FirstName"].ToString(),
                                LastName = reader["LastName"].ToString(),
                                DateOfBirth = (DateTime)reader["DateOfBirth"],
                                PhoneNumber = reader["PhoneNumber"]?.ToString(),
                                Email = reader["Email"]?.ToString(),
                                Address = reader["Address"]?.ToString(),
                                PostalCode = reader["PostalCode"]?.ToString(),
                                Occupation = reader["Occupation"]?.ToString(),
                                ApplicationType = reader["ApplicationType"]?.ToString(),
                                Sponsor1Name = reader["Sponsor1Name"]?.ToString(),
                                Sponsor1SignatureDate = (DateTime)reader["Sponsor1SignatureDate"],
                                Sponsor2Name = reader["Sponsor2Name"]?.ToString(),
                                Sponsor2SignatureDate = (DateTime)reader["Sponsor2SignatureDate"],
                                Status = reader["Status"]?.ToString(),
                                StatusComment = reader["StatusComment"]?.ToString(),
                                Approved = (bool)reader["Approved"],
                                ApprovedBy = reader["ApprovedBy"]?.ToString(),
                                ApplicationDate = (DateTime)reader["ApplicationDate"]
                            };
                        }
                    }
                }
            }

            return application;
        }


        public void UpdateMembershipApplicationReview(MembershipApplication application)
        {
            using (SqlConnection MyDataSource = DataConnectionYwang142())
            {
                MyDataSource.Open();
                using (SqlCommand SqlCmd = new SqlCommand("UpdateMembershipApplicationReview", MyDataSource))
                {
                    SqlCmd.CommandType = CommandType.StoredProcedure;

                    SqlCmd.Parameters.AddWithValue("@ApplicationID", application.ApplicationID);
                    SqlCmd.Parameters.AddWithValue("@Status", application.Status);
                    SqlCmd.Parameters.AddWithValue("@StatusComment", application.StatusComment ?? (object)DBNull.Value);
                    SqlCmd.Parameters.AddWithValue("@Approved", application.Approved);
                    SqlCmd.Parameters.AddWithValue("@ApprovedBy", application.Approved ? application.ApprovedBy : (object)DBNull.Value);

                    SqlCmd.ExecuteNonQuery();
                }
            }
        }

    }
}
