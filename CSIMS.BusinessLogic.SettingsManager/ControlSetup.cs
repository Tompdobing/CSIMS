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
        private const string  CSIMSExceptionMessage = "CSIMSHQ - Exception";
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
                KryptonMessageBox.Show(EX.Message, CSIMSExceptionMessage, KryptonMessageBoxButtons.OK, KryptonMessageBoxIcon.Error, KryptonMessageBoxDefaultButton.Button3);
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
                KryptonMessageBox.Show(EX.Message, CSIMSExceptionMessage, KryptonMessageBoxButtons.OK, KryptonMessageBoxIcon.Error, KryptonMessageBoxDefaultButton.Button3);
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
                KryptonMessageBox.Show(EX.Message, CSIMSExceptionMessage, KryptonMessageBoxButtons.OK, KryptonMessageBoxIcon.Error, KryptonMessageBoxDefaultButton.Button3);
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
                KryptonMessageBox.Show(EX.Message, CSIMSExceptionMessage, KryptonMessageBoxButtons.OK, KryptonMessageBoxIcon.Error, KryptonMessageBoxDefaultButton.Button3);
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
        /// <exception cref="SqlException">Thrown when a SQL Server error occurs.</exception>
        /// <exception cref="InvalidOperationException">Thrown when there is an issue with the state of the SqlConnection or SqlCommand objects.</exception>
        /// <exception cref="ConfigurationErrorsException">Thrown when there is an issue with the configuration settings.</exception>
        /// <exception cref="Exception">Thrown when a general error occurs.</exception>
        public void PopulateAdmissionsComboboxes(KryptonComboBox Gender)
        {
            using (var scon = new SqlConnection(connectionString))
            {
                try
                {
                    scon.Open();
                    using (var sqlCommand = new SqlCommand("[config].SELECT_ADMISSIONS_UI_CONFIG_SP", scon)
                    {
                        CommandType = System.Data.CommandType.StoredProcedure
                    })
                    using (var sqlDataReader = sqlCommand.ExecuteReader())
                    {
                        PopulateComboBox(Gender, sqlDataReader);

                        // Uncomment and use as needed for additional combo boxes:
                        // if (sqlDataReader.NextResult())
                        //     PopulateComboBox(Nationality, sqlDataReader);
                        // if (sqlDataReader.NextResult())
                        //     PopulateComboBox(ResidencyStatus, sqlDataReader);
                        // if (sqlDataReader.NextResult())
                        //     PopulateComboBox(CountyName, sqlDataReader);
                        // if (sqlDataReader.NextResult())
                        //     PopulateComboBox(Country, sqlDataReader);
                        // if (sqlDataReader.NextResult())
                        // {
                        //     PopulateComboBox(Relationship, sqlDataReader);
                        //     PopulateComboBox(ECRelationship, sqlDataReader);
                        // }
                    }
                }
                catch (Exception ex)
                {
                    KryptonMessageBox.Show(
                        ex.Message,
                        CSIMSExceptionMessage,
                        KryptonMessageBoxButtons.OK,
                        KryptonMessageBoxIcon.Error,
                        KryptonMessageBoxDefaultButton.Button3);
                }
            }
        }

        public void PopulateAdmissionsAddressComboboxes(KryptonComboBox AddressType)
        {
            using (var scon = new SqlConnection(connectionString))
            {
                try
                {
                    scon.Open();
                    using (var sqlCommand = new SqlCommand("[config].SELECT_ADMMISIONS_NEW_ADDRESS_COMBOXS_T", scon)
                    {
                        CommandType = System.Data.CommandType.StoredProcedure
                    })
                    using (var sqlDataReader = sqlCommand.ExecuteReader())
                    {
                        PopulateComboBox(AddressType, sqlDataReader);

                        // Uncomment and use as needed for additional combo boxes:
                        // if (sqlDataReader.NextResult())
                        //     PopulateComboBox(Nationality, sqlDataReader);
                        // if (sqlDataReader.NextResult())
                        //     PopulateComboBox(ResidencyStatus, sqlDataReader);
                        // if (sqlDataReader.NextResult())
                        //     PopulateComboBox(CountyName, sqlDataReader);
                        // if (sqlDataReader.NextResult())
                        //     PopulateComboBox(Country, sqlDataReader);
                        // if (sqlDataReader.NextResult())
                        // {
                        //     PopulateComboBox(Relationship, sqlDataReader);
                        //     PopulateComboBox(ECRelationship, sqlDataReader);
                        // }
                    }
                }
                catch (Exception ex)
                {
                    KryptonMessageBox.Show(
                        ex.Message,
                        CSIMSExceptionMessage,
                        KryptonMessageBoxButtons.OK,
                        KryptonMessageBoxIcon.Error,
                        KryptonMessageBoxDefaultButton.Button3);
                }
            }
        }

        private void PopulateComboBox(KryptonComboBox comboBox, SqlDataReader sqlDataReader)
        {
            comboBox.Items.Add("");
            while (sqlDataReader.Read())
            {
                comboBox.Items.Add(sqlDataReader[0].ToString());
            }
            comboBox.Sorted = true;
            comboBox.DropDownStyle = ComboBoxStyle.DropDownList; // Set the style to DropDownList for better UX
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
                KryptonMessageBox.Show(ex.Message, CSIMSExceptionMessage, KryptonMessageBoxButtons.OK, KryptonMessageBoxIcon.Error, KryptonMessageBoxDefaultButton.Button3);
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
                KryptonMessageBox.Show(ex.Message, CSIMSExceptionMessage, KryptonMessageBoxButtons.OK, KryptonMessageBoxIcon.Error, KryptonMessageBoxDefaultButton.Button3);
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
                SqlCommand sqlCommand = new SqlCommand("config.SELECT_ADMISSION_STATUS_SP", scon)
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
                KryptonMessageBox.Show(ex.Message, CSIMSExceptionMessage, KryptonMessageBoxButtons.OK, KryptonMessageBoxIcon.Error, KryptonMessageBoxDefaultButton.Button3);
            }
            finally
            {
                scon.Close();
            }
        }
    }
}
