using CSIMS.BusinessLogic.SettingsManager;
using Krypton.Toolkit;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSIMS.Administration.ITManagement
{
    public class HQDatabaseAdministration
    {
        private static readonly string connectionString = GlobalSettings.ConnectionString; // Assuming GlobalSettings.ConnectionString is your global connection string

        public static void ResetAdmissionsTables()
        {
            string storedProcedureName = "csimshq.ResetAdmissionsTables";

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    using (SqlCommand command = new SqlCommand(storedProcedureName, connection))
                    {
                        command.CommandType = System.Data.CommandType.StoredProcedure;
                        connection.Open();
                        command.ExecuteNonQuery();
                    }
                }

                KryptonMessageBox.Show("ResetAdmissionsTables completed successfully.", "Success", KryptonMessageBoxButtons.OK, KryptonMessageBoxIcon.SystemInformation);
            }
            catch (Exception ex)
            {
                KryptonMessageBox.Show($"An error occurred: {ex.Message}", "Error", KryptonMessageBoxButtons.OK, KryptonMessageBoxIcon.Error);
            }
        }
    }
}
