using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CSIMS.BusinessLogic.SecurityManager;
using CSIMS.BusinessLogic.SettingsManager;

namespace CSIMS.BusinessLogic.SettingsManager
{
    internal class SecurityDataAccess
    {
        private readonly string connectionString = GlobalSettings.ConnectionString;

        public void AddUser(string username, string password)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand("AddUser", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@Username", username);
                    command.Parameters.AddWithValue("@Password", password);

                    connection.Open();
                    command.ExecuteNonQuery();
                }
            }
        }
          public void CreateUser(string username, string password)
        {
            string encryptedPassword = PasswordHelper.EncryptPassword(password);

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand("csimshq.INSERT_NEW_USER_LOGIN_SP", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@Username", username);
                    command.Parameters.AddWithValue("@PasswordHash", encryptedPassword);
                    command.Parameters.AddWithValue("@StaffID", 1);
                    command.Parameters.AddWithValue("@Active", 1);
                    command.Parameters.AddWithValue("@CreatedBy", "CSIMS.HQ");
                    connection.Open();
                    command.ExecuteNonQuery();
                }
            }
    }
} 
}
