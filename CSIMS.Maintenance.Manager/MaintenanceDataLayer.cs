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

namespace CSIMS.Maintenance.Manager
{
    public class MaintenanceDataLayer
    {
        private readonly string connectionString = ConfigurationManager.ConnectionStrings["SQLCon"].ConnectionString;


        
        /// Populates maintenance data into the provided labels.
        /// </summary>
        /// <param name="mainstartlbl">The label to display the maintenance start date.</param>
        /// <param name="mainendlbl">The label to display the maintenance end date.</param>
        /// <param name="MessageDesc">The message description to be updated with maintenance details.</param>
        public void PopulateMaintenanceData(KryptonLabel mainstartlbl, KryptonLabel mainendlbl, string MessageDesc)
        {
            SqlConnection scon = new SqlConnection(connectionString);
            string startlbl = mainstartlbl.Text;;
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

                    DateTime Start = DateTime.Parse(sqlDataReader[1].ToString());
                    mainstartlbl.Text = mainstartlbl.Text + ' ' + Start;

                    DateTime End = DateTime.Parse(sqlDataReader[2].ToString());
                    mainendlbl.Text = mainendlbl.Text + ' ' + End;


                }
            }

            catch (SqlException SQLException)
            {
                KryptonMessageBox.Show("CSIMSHQ Encountered an error \n\n" + SQLException.Message, "CSIMSHQ - Error", KryptonMessageBoxButtons.OK, KryptonMessageBoxIcon.Error, KryptonMessageBoxDefaultButton.Button3);
                return;
            }
            catch (Exception ex)
            {
                KryptonMessageBox.Show("CSIMSHQ Encountered an error \n\n" + ex.Message, "CSIMSHQ - Error", KryptonMessageBoxButtons.OK, KryptonMessageBoxIcon.Error, KryptonMessageBoxDefaultButton.Button3);
                return;
            }
            finally
            {
                scon.Close();
            }

        }


        /// <summary>
        /// Checks if the application is currently in maintenance mode.
        /// </summary>
        /// <returns>True if the application is in maintenance mode, otherwise false.</returns>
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
                KryptonMessageBox.Show("CSIMSHQ Encountered an error \n\n" + SQLException.Message, "CSIMSHQ - Error", KryptonMessageBoxButtons.OK, KryptonMessageBoxIcon.Error, KryptonMessageBoxDefaultButton.Button3);
                return false;
            }
            catch (Exception ex)
            {
                KryptonMessageBox.Show("CSIMSHQ Encountered an error \n\n" + ex.Message, "CSIMSHQ - Error", KryptonMessageBoxButtons.OK, KryptonMessageBoxIcon.Error, KryptonMessageBoxDefaultButton.Button3);
                return false;
            }
            finally
            {
                scon.Close();
            }
        }

    }
}
