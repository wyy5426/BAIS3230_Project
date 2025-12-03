using BAIS3130_Demonstration.Domain;
using Microsoft.Data.SqlClient;
using System.Data;

namespace BAIS3130_Demonstration.TechnicalServices
{
    public class Users
    {
        static SqlConnection DataConnectionYwang142()
        {
            SqlConnection MyDataSource = new SqlConnection(); // declaration
            MyDataSource.ConnectionString = @"Persist Security Info = False; Database = ywang142; User ID = **; Password = **; server = **;";
            return MyDataSource;
        }

        public bool CreateUser(User newUser) // parameter, Camel Case
        {
            bool Success = false;

            SqlConnection MyDataSource = DataConnectionYwang142();
            MyDataSource.Open();

            SqlCommand SqlCommand = new()
            {
                Connection = MyDataSource,
                CommandType = CommandType.StoredProcedure,
                CommandText = "CreateUser"
            };

            SqlParameter SqlCommandParameter;

            SqlCommandParameter = new()
            {
                ParameterName = "@UserName",
                SqlDbType = SqlDbType.VarChar,
                Direction = ParameterDirection.Input,
                SqlValue = newUser.UserName
            };
            SqlCommand.Parameters.Add(SqlCommandParameter);

            SqlCommandParameter = new()
            {
                ParameterName = "@MemberID",
                SqlDbType = SqlDbType.VarChar,
                Direction = ParameterDirection.Input,
                Value = (object?)newUser.MemberID ?? DBNull.Value
            };
            SqlCommand.Parameters.Add(SqlCommandParameter);

            SqlCommandParameter = new()
            {
                ParameterName = "@Email",
                SqlDbType = SqlDbType.VarChar,
                Direction = ParameterDirection.Input,
                SqlValue = newUser.Email
            };
            SqlCommand.Parameters.Add(SqlCommandParameter);

            SqlCommandParameter = new()
            {
                ParameterName = "@Password",
                SqlDbType = SqlDbType.VarChar,
                Direction = ParameterDirection.Input,
                SqlValue = newUser.Password
            };
            SqlCommand.Parameters.Add(SqlCommandParameter);

            SqlCommandParameter = new()
            {
                ParameterName = "@Role",
                SqlDbType = SqlDbType.VarChar,
                Direction = ParameterDirection.Input,
                SqlValue = newUser.Role
            };
            SqlCommand.Parameters.Add(SqlCommandParameter);


            SqlCommand.ExecuteNonQuery();

            MyDataSource.Close();
            Success = true;

            return Success;
        }

        public Domain.User GetUser(string email)
        {
            Domain.User ExistingUser = new Domain.User();
            SqlConnection MyDataSource = DataConnectionYwang142();
            MyDataSource.Open();

            SqlCommand SqlCommand = new()
            {
                Connection = MyDataSource,
                CommandType = CommandType.StoredProcedure,
                CommandText = "FindUserByEmail"
            };

            SqlParameter SqlCmdParameter = new()
            {
                ParameterName = "@Email",
                SqlDbType = SqlDbType.VarChar,
                Direction = ParameterDirection.Input,
                SqlValue = email
            };
            SqlCommand.Parameters.Add(SqlCmdParameter);

            SqlDataReader SqlDataReader = SqlCommand.ExecuteReader();
            if (SqlDataReader.HasRows)
            {
                SqlDataReader.Read();
                ExistingUser = new User
                {
                    UserName = (string)SqlDataReader["Username"],
                    MemberID = SqlDataReader["MemberID"] == DBNull.Value ? null : (int?)SqlDataReader["MemberID"],
                    Password = (string)SqlDataReader["Password"],
                    Email = email,
                    Role = (string)SqlDataReader["Role"]
                };
            }

            MyDataSource.Close();

            return ExistingUser;
        }
    }
}
