using Krypton.Toolkit;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;
using Label = System.Windows.Forms.Label;
using CSIMS.BusinessLogic.SettingsManager;
using System.Globalization;
using System.Runtime.CompilerServices;

namespace CSIMS.Maintenance.Manager
{
    public class MaintenanceDataLayer
    {
        
        private readonly string connectionString = GlobalSettings.ConnectionString;
        private const string MaintenanceMessage = "CSIMSHQ - Error";
        private const string MaintenanceMessageTitle = "CSIMSHQ Encountered an error \n\n";
        public void PopulateMaintenanceData(KryptonLabel mainstartlbl, KryptonLabel mainendlbl, string MessageDesc)
        {
            SqlConnection scon = new SqlConnection(connectionString);
            var startlblBuilder = new StringBuilder(mainstartlbl.Text);
            try
            {
                scon.Open();
                SqlCommand sqlCommand = new SqlCommand("[csimshq].[SELECT_MAINTENANCE_DETAILS_SP]", scon)
                {
                    CommandType = System.Data.CommandType.StoredProcedure
                };
                SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
                while (sqlDataReader.Read())
                {
                    MessageDesc = MessageDesc + Environment.NewLine + Environment.NewLine + sqlDataReader[0].ToString();

                    DateTime Start = DateTime.Parse(sqlDataReader[1].ToString(), new CultureInfo("en-US"));
                    startlblBuilder.Append(' ').Append(Start);

                    DateTime End = DateTime.Parse(sqlDataReader[2].ToString(), new CultureInfo("en-US"));
                    startlblBuilder.Append(' ').Append(End);
                }
            }
            catch (SqlException SQLException)
            {
                KryptonMessageBox.Show(MaintenanceMessageTitle + SQLException.Message, MaintenanceMessage, KryptonMessageBoxButtons.OK, KryptonMessageBoxIcon.Error, KryptonMessageBoxDefaultButton.Button3);
            }
            catch (Exception ex)
            {
                KryptonMessageBox.Show(MaintenanceMessageTitle + ex.Message, MaintenanceMessage, KryptonMessageBoxButtons.OK, KryptonMessageBoxIcon.Error, KryptonMessageBoxDefaultButton.Button3);
            }
            finally
            {
                scon.Close();
            }
        }

        public bool CheckIfInMaintenance()
        {
            SqlConnection scon = new SqlConnection(connectionString);
            try
            {
                scon.Open();
                SqlCommand sqlCommand = new SqlCommand("csimshq.SELECT_IF_IN_MAINTENANCE_MODE_SP", scon)
                {
                    CommandType = System.Data.CommandType.StoredProcedure
                };
                
                SqlDataReader reader = sqlCommand.ExecuteReader();
                if (reader.Read())
                {
                    return true;
                }
                else
                {
                    return false;
                }

            }

            catch (SqlException SQLException)
            {
                KryptonMessageBox.Show(MaintenanceMessageTitle + SQLException.Message, MaintenanceMessage, KryptonMessageBoxButtons.OK, KryptonMessageBoxIcon.Error, KryptonMessageBoxDefaultButton.Button3);
                return false;
            }
            catch (Exception ex)
            {
                KryptonMessageBox.Show(MaintenanceMessageTitle + ex.Message, MaintenanceMessage, KryptonMessageBoxButtons.OK, KryptonMessageBoxIcon.Error, KryptonMessageBoxDefaultButton.Button3);
                return false;
            }
            finally
            {
                scon.Close();
            }
        }

    }
}
