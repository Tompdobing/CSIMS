using Krypton.Toolkit;
using System
    ;
using System.Configuration;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace CSIMS.BusinessLogic.SettingsManager
{
    public class ControlSetup
    {

        private string SQLConnectionString = ConfigurationManager.AppSettings["SQLConnection"];
        string connectionString = ConfigurationManager.ConnectionStrings["SQLCon"].ConnectionString;


        public void PopulateFormNames(Krypton.Toolkit.KryptonComboBox ControlName)
        {
            SqlConnection scon = new SqlConnection(connectionString);
            try
            {
                scon.Open();
                SqlCommand sqlCommand = new SqlCommand("config.SELECT_FORMS_T", scon)
                {
                    CommandType = System.Data.CommandType.StoredProcedure
                };
                SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
                while (sqlDataReader.Read())
                {
                    ControlName.Items.Add(sqlDataReader[0].ToString());

                }
                ControlName.Items.Add("");
                ControlName.Sorted = true;
            }
            catch (Exception EX)
            {
                KryptonMessageBox.Show(EX.Message, "CSIMSHQ - Exception", KryptonMessageBoxButtons.OK, KryptonMessageBoxIcon.Error, KryptonMessageBoxDefaultButton.Button3);

            }
            finally
            {
                scon.Close();
            }
        }

        /// <summary>
        /// Retrieves the value of a specific control from the database.
        /// </summary>
        /// <param name="controlName">The name of the control.</param>
        /// <returns>The value of the control, or null if the control does not exist.</returns>
        public string getControlValue(string controlName)
        {
            SqlConnection scon = new SqlConnection(connectionString);
            string result = null;
            try
            {
                scon.Open();
                SqlCommand sqlCommand = new SqlCommand("config.SELECT_CONTROL_VALUES_SP", scon)
                {
                    CommandType = System.Data.CommandType.StoredProcedure
                };
                sqlCommand.Parameters.AddWithValue("@ControlName", controlName);
                SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
                while (sqlDataReader.Read())
                {
                    result = sqlDataReader[0].ToString();
                }
            }
            catch (Exception EX)
            {
                KryptonMessageBox.Show(EX.Message, "CSIMSHQ - Exception", KryptonMessageBoxButtons.OK, KryptonMessageBoxIcon.Error, KryptonMessageBoxDefaultButton.Button3);
            }
            finally
            {
                //close the connection 
            }
            return result;
        }

        public void PopulateGenderCombobox(Krypton.Toolkit.KryptonComboBox GenderCombo, KryptonForm Form, Action onLock)
        {
            SqlConnection scon = new SqlConnection(connectionString);
            try
            {
                scon.Open();
                SqlCommand sqlCommand = new SqlCommand("config.SELECT_GENDERS_SP", scon)
                {
                    CommandType = System.Data.CommandType.StoredProcedure
                };
                SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
                GenderCombo.Items.Add("");
                while (sqlDataReader.Read())
                {
                    GenderCombo.Items.Add(sqlDataReader[0].ToString());

                }

                GenderCombo.Sorted = true;
            }
            catch (SqlException SQLEx)
            {
                KryptonMessageBox.Show("A SQL Server Exception Occurred and caused a fatal error within CSIMS.\n\n The form will now lock\n\nPlease " +
                    "contact your Support Engineer at CSIMSHQ\n\nMessage: " + SQLEx.Message, "CSIMSHQ - SQLException", KryptonMessageBoxButtons.OK, KryptonMessageBoxIcon.Error, KryptonMessageBoxDefaultButton.Button3);
                foreach (Control item in Form.Controls)
                {
                    item.Enabled = false;
                }
                onLock?.Invoke();
            }
            catch (Exception EX)
            {
                KryptonMessageBox.Show(EX.Message, "CSIMSHQ - Exception", KryptonMessageBoxButtons.OK, KryptonMessageBoxIcon.Error, KryptonMessageBoxDefaultButton.Button3);
                foreach (Control item in Form.Controls)
                {
                    item.Enabled = false;
                }
                onLock?.Invoke();
            }


            finally
            {
                scon.Close();
            }
        }

        public void PopulateDeviceType(KryptonComboBox DeviceTypeCombo)
        {
            SqlConnection scon = new SqlConnection(connectionString);
            try
            {
                scon.Open();
                SqlCommand sqlCommand = new SqlCommand("config.SELECT_DEVICE_TYPE_SP", scon)
                {
                    CommandType = System.Data.CommandType.StoredProcedure
                };
                SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
                DeviceTypeCombo.Items.Add("");
                while (sqlDataReader.Read())
                {
                    DeviceTypeCombo.Items.Add(sqlDataReader[0].ToString());

                }
                DeviceTypeCombo.Sorted = true;
            }
            catch (Exception EX)
            {
                KryptonMessageBox.Show(EX.Message, "CSIMSHQ - Exception", KryptonMessageBoxButtons.OK, KryptonMessageBoxIcon.Error, KryptonMessageBoxDefaultButton.Button3);

            }
            finally
            {
                scon.Close();
            }
        }

        public void PopulateAdmissionsComboboxes(KryptonComboBox Nationality, KryptonComboBox Relationship, KryptonComboBox BehaviourLevel,
                                                KryptonComboBox Ethnicity, KryptonComboBox TranspotrMode, KryptonComboBox MotherTounge)
        {
            SqlConnection scon = new SqlConnection(connectionString);
            try
            {
                scon.Open();
                SqlCommand sqlCommand = new SqlCommand("config.ADMISSIONS_POPULATE_ADMISSIONS_COMBOBOX_SP", scon)
                {
                    CommandType = System.Data.CommandType.StoredProcedure
                };
                SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
                Nationality.Items.Add("");
                Relationship.Items.Add("");
                BehaviourLevel.Items.Add("");
                Ethnicity.Items.Add("");
                TranspotrMode.Items.Add("");
                while (sqlDataReader.Read())
                {
                    Nationality.Items.Add(sqlDataReader[0].ToString());

                }
                Nationality.Sorted = true;
                if (sqlDataReader.NextResult())
                {
                    while (sqlDataReader.Read())
                    {
                        Relationship.Items.Add(sqlDataReader[0].ToString());

                    }
                    Relationship.Sorted = true;
                }
                if (sqlDataReader.NextResult())
                {
                    while (sqlDataReader.Read())
                    {
                        BehaviourLevel.Items.Add(sqlDataReader[0].ToString());

                    }
                    BehaviourLevel.Sorted = true;
                }
                if (sqlDataReader.NextResult())
                {
                    while (sqlDataReader.Read())
                    {
                        Ethnicity.Items.Add(sqlDataReader[0].ToString());

                    }
                    Ethnicity.Sorted = true;
                }
                if (sqlDataReader.NextResult())
                {
                    while (sqlDataReader.Read())
                    {
                        TranspotrMode.Items.Add(sqlDataReader[0].ToString());

                    }
                    TranspotrMode.Sorted = true;
                }
                if (sqlDataReader.NextResult())
                {
                    while (sqlDataReader.Read())
                    {
                        MotherTounge.Items.Add(sqlDataReader[0].ToString());

                    }
                }
            }
            catch (Exception EX)
            {
                KryptonMessageBox.Show(EX.Message, "CSIMSHQ - Exception", KryptonMessageBoxButtons.OK, KryptonMessageBoxIcon.Error, KryptonMessageBoxDefaultButton.Button3);

            }
            finally
            {
                scon.Close();
            }
        }

        public void PopulateSearchAdmissionsCombos(KryptonComboBox ComboType, KryptonComboBox ComboStatus)
        {
            SqlConnection scon = new SqlConnection(connectionString);
            try
            {
                scon.Open();
                SqlCommand sqlCommand = new SqlCommand("config.SElECT_CONTROL_VALUES_FOR_ADMISSIONS_SEARCH_SP", scon)
                {
                    CommandType = System.Data.CommandType.StoredProcedure
                };
                ComboType.Items.Add("");
                 ComboStatus.Items.Add("");
                SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
                while (sqlDataReader.Read())
                {
                    //AdmissionsType.Items.Add(sqlDataReader[0].ToString());
                    
                    ComboType.Items.Add(sqlDataReader[0].ToString());
                }
                if (sqlDataReader.NextResult())
                {
                    while (sqlDataReader.Read())
                    {
                        ComboStatus.Items.Add(sqlDataReader[0].ToString());

                    }
                    ComboStatus.Sorted = true;
                }
                //AdmissionsType.Sorted = true;
            }
            catch (Exception EX)
            {
                KryptonMessageBox.Show(EX.Message, "CSIMSHQ - Exception", KryptonMessageBoxButtons.OK, KryptonMessageBoxIcon.Error, KryptonMessageBoxDefaultButton.Button3);

            }
            finally
            {
                scon.Close();
            }
        }
    }
}
