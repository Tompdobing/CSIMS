using Krypton.Toolkit;
using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Diagnostics.Contracts;
using System.Windows.Forms;

namespace CSIMS.BusinessLogic.SettingsManager
{
    public class ControlSetup
    {

        private readonly string connectionString = GlobalSettings.ConnectionString;

        /// <summary>
        /// Populates the given combo box with form names from the database.
        /// </summary>
        /// <param name="ControlName">The combo box to populate with form names.</param>
        /// <exception cref="SqlException">Thrown when a SQL Server error occurs.</exception>
        /// <exception cref="InvalidOperationException">Thrown when there is an issue with the state of the SqlConnection or SqlCommand objects.</exception>
        /// <exception cref="ConfigurationErrorsException">Thrown when there is an issue with the configuration settings.</exception>
        /// <exception cref="Exception">Thrown when a general error occurs.</exception>
        public void PopulateFormNames(KryptonComboBox ControlName)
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
        /// <exception cref="SqlException">Thrown when a SQL Server error occurs.</exception>
        /// <exception cref="InvalidOperationException">Thrown when there is an issue with the state of the SqlConnection or SqlCommand objects.</exception>
        /// <exception cref="ConfigurationErrorsException">Thrown when there is an issue with the configuration settings.</exception>
        /// <exception cref="Exception">Thrown when a general error occurs.</exception>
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

        /// <summary>
        /// Populates the given combo box with gender values from the database and handles form locking on error.
        /// </summary>
        /// <param name="GenderCombo">The combo box to populate with gender values.</param>
        /// <param name="Form">The form to lock on error.</param>
        /// <param name="onLock">The action to perform when the form is locked.</param>
        /// <exception cref="SqlException">Thrown when a SQL Server error occurs.</exception>
        /// <exception cref="InvalidOperationException">Thrown when there is an issue with the state of the SqlConnection or SqlCommand objects.</exception>
        /// <exception cref="ConfigurationErrorsException">Thrown when there is an issue with the configuration settings.</exception>
        /// <exception cref="Exception">Thrown when a general error occurs.</exception>
        public void PopulateGenderCombobox(KryptonComboBox GenderCombo, KryptonForm Form, Action onLock)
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

        /// <summary>
        /// Populates the given combo box with device type values from the database.
        /// </summary>
        /// <param name="DeviceTypeCombo">The combo box to populate with device type values.</param>
        /// <exception cref="SqlException">Thrown when a SQL Server error occurs.</exception>
        /// <exception cref="InvalidOperationException">Thrown when there is an issue with the state of the SqlConnection or SqlCommand objects.</exception>
        /// <exception cref="ConfigurationErrorsException">Thrown when there is an issue with the configuration settings.</exception>
        /// <exception cref="Exception">Thrown when a general error occurs.</exception>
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

        /// <summary>
        /// Populates the given combo boxes with admissions-related values from the database.
        /// </summary>
        /// <param name="Gender">The combo box to populate with gender values.</param>
        /// <param name="Nationality">The combo box to populate with nationality values.</param>
        /// <param name="Relationship">The combo box to populate with relationship values.</param>
        /// <param name="BehaviourLevel">The combo box to populate with behavior level values.</param>
        /// <param name="TransportMode">The combo box to populate with transport mode values.</param>
        /// <param name="Ethnicity">The combo box to populate with ethnicity values.</param>
        /// <param name="Language">The combo box to populate with mother tongue values.</param>
        /// <param name="Religion">The combo box to populate with religion values.</param>
        /// <param name="Counties">The combo box to populate with county values.</param>
        /// <param name="EmergencyRelation">The combo box to populate with emergency relation values.</param>
        /// <param name="Country">The combo box to populate with country values.</param>
        /// <param name="ResidencyStatus">The combo box to populate with residency status values.</param>
        /// <exception cref="SqlException">Thrown when a SQL Server error occurs.</exception>
        /// <exception cref="InvalidOperationException">Thrown when there is an issue with the state of the SqlConnection or SqlCommand objects.</exception>
        /// <exception cref="ConfigurationErrorsException">Thrown when there is an issue with the configuration settings.</exception>
        /// <exception cref="Exception">Thrown when a general error occurs.</exception>
        public void PopulateAdmissionsComboboxes(KryptonComboBox Gender, KryptonComboBox Nationality, KryptonComboBox Relationship, KryptonComboBox BehaviourLevel,
                                                 KryptonComboBox TransportMode, KryptonComboBox Ethnicity, KryptonComboBox Language, KryptonComboBox Religion,
                                                 KryptonComboBox Counties, KryptonComboBox EmergencyRelation, KryptonComboBox Country, KryptonComboBox ResidencyStatus)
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

                Gender.Items.Add("");
                while (sqlDataReader.Read())
                {
                    Gender.Items.Add(sqlDataReader[0].ToString());
                }
                Gender.Sorted = true;

                // Move to the next result set for Nationality
                if (sqlDataReader.NextResult())
                {
                    Nationality.Items.Add("");
                    while (sqlDataReader.Read())
                    {
                        Nationality.Items.Add(sqlDataReader[0].ToString());
                    }
                    Nationality.Sorted = true;
                }

                // Move to the next result set for Relationship
                if (sqlDataReader.NextResult())
                {
                    Relationship.Items.Add("");
                    while (sqlDataReader.Read())
                    {
                        Relationship.Items.Add(sqlDataReader[0].ToString());
                    }
                    Relationship.Sorted = true;
                }

                // Move to the next result set for BehaviourLevel
                if (sqlDataReader.NextResult())
                {
                    BehaviourLevel.Items.Add("");
                    while (sqlDataReader.Read())
                    {
                        BehaviourLevel.Items.Add(sqlDataReader[0].ToString());
                    }
                    BehaviourLevel.Sorted = true;
                }

                // Move to the next result set for TransportMode
                if (sqlDataReader.NextResult())
                {
                    TransportMode.Items.Add("");
                    while (sqlDataReader.Read())
                    {
                        TransportMode.Items.Add(sqlDataReader[0].ToString());
                    }
                    TransportMode.Sorted = true;
                }

                // Move to the next result set for Ethnicity
                if (sqlDataReader.NextResult())
                {
                    Ethnicity.Items.Add("");
                    while (sqlDataReader.Read())
                    {
                        Ethnicity.Items.Add(sqlDataReader[0].ToString());
                    }
                    Ethnicity.Sorted = true;
                }

                // Move to the next result set for Language
                if (sqlDataReader.NextResult())
                {
                    Language.Items.Add("");
                    while (sqlDataReader.Read())
                    {
                        Language.Items.Add(sqlDataReader[0].ToString());
                    }
                    Language.Sorted = true;
                }

                // Move to the next result set for Religion
                if (sqlDataReader.NextResult())
                {
                    Religion.Items.Add("");
                    while (sqlDataReader.Read())
                    {
                        Religion.Items.Add(sqlDataReader[0].ToString());
                    }
                    Religion.Sorted = true;
                }

                // Move to the next result set for Counties
                if (sqlDataReader.NextResult())
                {
                    Counties.Items.Add("");
                    while (sqlDataReader.Read())
                    {
                        Counties.Items.Add(sqlDataReader[0].ToString());
                    }
                    Counties.Sorted = true;
                }

                // Move to the next result set for EmergencyRelation
                if (sqlDataReader.NextResult())
                {
                    EmergencyRelation.Items.Add("");
                    while (sqlDataReader.Read())
                    {
                        EmergencyRelation.Items.Add(sqlDataReader[0].ToString());
                    }
                    EmergencyRelation.Sorted = true;
                }

                if (sqlDataReader.NextResult())
                {
                    Country.Items.Add("");
                    while (sqlDataReader.Read())
                    {
                        Country.Items.Add(sqlDataReader[0].ToString());
                    }
                    Country.Sorted = true;
                }

                if (sqlDataReader.NextResult())
                {
                    ResidencyStatus.Items.Add("");
                    while (sqlDataReader.Read())
                    {
                        ResidencyStatus.Items.Add(sqlDataReader[0].ToString());
                    }
                    ResidencyStatus.Sorted = true;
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

        /// <summary>
        /// Populates the given combo boxes with control values for admissions search from the database.
        /// </summary>
        /// <param name="ComboType">The combo box to populate with control types.</param>
        /// <param name="ComboStatus">The combo box to populate with control statuses.</param>
        /// <exception cref="SqlException">Thrown when a SQL Server error occurs.</exception>
        /// <exception cref="InvalidOperationException">Thrown when there is an issue with the state of the SqlConnection or SqlCommand objects.</exception>
        /// <exception cref="ConfigurationErrorsException">Thrown when there is an issue with the configuration settings.</exception>
        /// <exception cref="Exception">Thrown when a general error occurs.</exception>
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
            }
            catch (SqlException sqlEx)
            {
                KryptonMessageBox.Show(sqlEx.Message, "CSIMSHQ - SqlException", KryptonMessageBoxButtons.OK, KryptonMessageBoxIcon.Error, KryptonMessageBoxDefaultButton.Button3);
            }
            catch (InvalidOperationException invalidOpEx)
            {
                KryptonMessageBox.Show(invalidOpEx.Message, "CSIMSHQ - InvalidOperationException", KryptonMessageBoxButtons.OK, KryptonMessageBoxIcon.Error, KryptonMessageBoxDefaultButton.Button3);
            }
            catch (ConfigurationErrorsException configEx)
            {
                KryptonMessageBox.Show(configEx.Message, "CSIMSHQ - ConfigurationErrorsException", KryptonMessageBoxButtons.OK, KryptonMessageBoxIcon.Error, KryptonMessageBoxDefaultButton.Button3);
            }
            catch (Exception ex)
            {
                KryptonMessageBox.Show(ex.Message, "CSIMSHQ - Exception", KryptonMessageBoxButtons.OK, KryptonMessageBoxIcon.Error, KryptonMessageBoxDefaultButton.Button3);
            }
            finally
            {
                scon.Close();
            }
        }

        ///<summary>
        /// Populates the given checked list box with medical conditions from the database.
        /// </summary>
        /// <param name="MedicalConditionCombo">The checked list box to populate with medical conditions.</param>
        /// <exception cref="SqlException">Thrown when a SQL Server error occurs.</exception>
        /// <exception cref="InvalidOperationException">Thrown when there is an issue with the state of the SqlConnection or SqlCommand objects.</exception>
        /// <exception cref="ConfigurationErrorsException">Thrown when there is an issue with the configuration settings.</exception>
        /// <exception cref="Exception">Thrown when a general error occurs.</exception>
        public void GetMedicalConditions(KryptonCheckedListBox MedicalConditionCombo)
        {
            SqlConnection scon = new SqlConnection(connectionString);
            try
            {
                scon.Open();
                SqlCommand sqlCommand = new SqlCommand("config.SELECT_MEDICAL_CONDITIONS", scon)
                {
                    CommandType = System.Data.CommandType.StoredProcedure
                };
                SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
                MedicalConditionCombo.Items.Add("");
                while (sqlDataReader.Read())
                {
                    MedicalConditionCombo.Items.Add(sqlDataReader[0].ToString());
                }
                MedicalConditionCombo.Sorted = true;
            }
            catch (SqlException sqlEx)
            {
                KryptonMessageBox.Show(sqlEx.Message, "CSIMSHQ - SqlException", KryptonMessageBoxButtons.OK, KryptonMessageBoxIcon.Error, KryptonMessageBoxDefaultButton.Button3);
            }
            catch (InvalidOperationException invalidOpEx)
            {
                KryptonMessageBox.Show(invalidOpEx.Message, "CSIMSHQ - InvalidOperationException", KryptonMessageBoxButtons.OK, KryptonMessageBoxIcon.Error, KryptonMessageBoxDefaultButton.Button3);
            }
            catch (ConfigurationErrorsException configEx)
            {
                KryptonMessageBox.Show(configEx.Message, "CSIMSHQ - ConfigurationErrorsException", KryptonMessageBoxButtons.OK, KryptonMessageBoxIcon.Error, KryptonMessageBoxDefaultButton.Button3);
            }
            catch (Exception ex)
            {
                KryptonMessageBox.Show(ex.Message, "CSIMSHQ - Exception", KryptonMessageBoxButtons.OK, KryptonMessageBoxIcon.Error, KryptonMessageBoxDefaultButton.Button3);
            }
            finally
            {
                scon.Close();
            }
        }

        public void GetAdmissionStatus(KryptonComboBox Statuscmb)
        {
            SqlConnection scon = new SqlConnection(connectionString);
            try
            {
                scon.Open();
                SqlCommand sqlCommand = new SqlCommand("config.SElECT_ADMISSION_STATUS_SP", scon)
                {
                    CommandType = System.Data.CommandType.StoredProcedure
                };
                SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
                Statuscmb.Items.Add("");
                while (sqlDataReader.Read())
                {
                    Statuscmb.Items.Add(sqlDataReader[0].ToString());
                }
                Statuscmb.Sorted = true;
            }
            catch (SqlException sqlEx)
            {
                KryptonMessageBox.Show(sqlEx.Message, "CSIMSHQ - SqlException", KryptonMessageBoxButtons.OK, KryptonMessageBoxIcon.Error, KryptonMessageBoxDefaultButton.Button3);
            }
            catch (InvalidOperationException invalidOpEx)
            {
                KryptonMessageBox.Show(invalidOpEx.Message, "CSIMSHQ - InvalidOperationException", KryptonMessageBoxButtons.OK, KryptonMessageBoxIcon.Error, KryptonMessageBoxDefaultButton.Button3);
            }
            catch (ConfigurationErrorsException configEx)
            {
                KryptonMessageBox.Show(configEx.Message, "CSIMSHQ - ConfigurationErrorsException", KryptonMessageBoxButtons.OK, KryptonMessageBoxIcon.Error, KryptonMessageBoxDefaultButton.Button3);
            }
            catch (Exception ex)
            {
                KryptonMessageBox.Show(ex.Message, "CSIMSHQ - Exception", KryptonMessageBoxButtons.OK, KryptonMessageBoxIcon.Error, KryptonMessageBoxDefaultButton.Button3);
            }
            finally
            {
                scon.Close();
            }
        }
    }
}
