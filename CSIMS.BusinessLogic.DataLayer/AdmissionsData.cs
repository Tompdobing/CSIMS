using CSIMS.BusinessLogic.SettingsManager;
using Krypton.Toolkit;
using Krypton.Toolkit.Suite.Extended.AdvancedDataGridView;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace CSIMS.BusinessLogic.DataLayer
{
    /// <summary>
    /// Handles data operations related to student admissions.
    /// </summary>
    public class AdmissionsData
    {
        private readonly string connectionString = GlobalSettings.ConnectionString;

        /// <summary>
        ///  Retrieves all student admissions from the database and displays them in the provided DataGridView.
        /// </summary>
        /// <param name="dataGridView">The DataGridView where the student admissions data will be displayed.</param>
        public void GetAllStudentAdmissions(KryptonAdvancedDataGridView dataGridView)
        {
            var sqlConnection = new SqlConnection(connectionString);

            try
            {
                sqlConnection.Open();

                var sqlCommand = new SqlCommand("[admissions].[SELECT_ALL_STUDENT_ADMISSIONS_SP]", sqlConnection)
                {
                    CommandType = System.Data.CommandType.StoredProcedure

                };

                using (SqlDataAdapter adapter = new SqlDataAdapter(sqlCommand))
                {
                    var customers = new DataTable();
                    adapter.Fill(customers);
                    dataGridView.DataSource = customers;
                }

                dataGridView.ReadOnly = true;
                dataGridView.AllowUserToAddRows = false;

                foreach (DataGridViewColumn column in dataGridView.Columns)
                    column.SortMode = DataGridViewColumnSortMode.NotSortable;


                dataGridView.AllowUserToOrderColumns = false;
                dataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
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
                sqlConnection.Close();
            }
        }

        /// <summary>
        /// Retrieves student admission records from the database.
        /// </summary>
        /// <returns>A DataTable containing the student admission records.</returns>
        /// <example> </example>
        public DataTable GetDataFromDatabase()
        {
            DataTable dt = new DataTable();

            using (SqlConnection sqlConnection = new SqlConnection(connectionString))
            {
                try
                {
                    sqlConnection.Open();

                    using (SqlCommand sqlCommand = new SqlCommand("admissions.SELECT_STUDENT_ADMISSION_RECORD_SP", sqlConnection))
                    {
                        sqlCommand.CommandType = CommandType.StoredProcedure;
                        sqlCommand.Parameters.AddWithValue("@AdmissionID", 1);
                        using (SqlDataAdapter adapter = new SqlDataAdapter(sqlCommand))
                        {
                            adapter.Fill(dt);
                        }
                    }
                    return dt;
                }
                catch (SqlException SQLException)
                {
                    KryptonMessageBox.Show("CSIMSHQ Encountered an error \n\n" + SQLException.Message, "CSIMSHQ - Error", KryptonMessageBoxButtons.OK, KryptonMessageBoxIcon.Error, KryptonMessageBoxDefaultButton.Button3);
                }
                catch (Exception ex)
                {
                    KryptonMessageBox.Show("CSIMSHQ Encountered an error \n\n" + ex.Message, "CSIMSHQ - Error", KryptonMessageBoxButtons.OK, KryptonMessageBoxIcon.Error, KryptonMessageBoxDefaultButton.Button3);
                }
                finally
                {
                    sqlConnection.Close();
                }
            }
            return dt;
        }

        /// <summary>
        /// Retrieves all student admissions from the database and displays them in the provided DataGridView.
        /// </summary>
        /// <param name="dataGridView">The DataGridView where the student admissions data will be displayed.</param>
        public void PopulateAdmissionsToDataGridView(KryptonAdvancedDataGridView dataGridView)
        {
            var sqlConnection = new SqlConnection(connectionString);

            try
            {
                sqlConnection.Open();

                var sqlCommand = new SqlCommand("[admissions].[SELECT_ACTIVE_ADMISSIONS_FOR_CURRENT_YEAR_SP]", sqlConnection)
                {
                    CommandType = System.Data.CommandType.StoredProcedure

                };

                using (SqlDataAdapter adapter = new SqlDataAdapter(sqlCommand))
                {
                    var customers = new DataTable();
                    adapter.Fill(customers);
                    dataGridView.DataSource = customers;
                }

                dataGridView.AllowUserToAddRows = false;

                foreach (DataGridViewColumn column in dataGridView.Columns)
                    column.SortMode = DataGridViewColumnSortMode.NotSortable;


                dataGridView.AllowUserToOrderColumns = false;
                dataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            }
            catch (SqlException SQLException)
            {
                KryptonMessageBox.Show("CSIMSHQ Encountered an error \n\n" + SQLException.Message, "CSIMSHQ - Error", KryptonMessageBoxButtons.OK, KryptonMessageBoxIcon.Error, KryptonMessageBoxDefaultButton.Button3);
            }
            catch (Exception ex)
            {
                KryptonMessageBox.Show("CSIMSHQ Encountered an error \n\n" + ex.Message, "CSIMSHQ - Error", KryptonMessageBoxButtons.OK, KryptonMessageBoxIcon.Error, KryptonMessageBoxDefaultButton.Button3);
            }
            finally
            {
                sqlConnection.Close();
            }
        }


        /// <summary>
        /// Submits a student admission to the database.
        /// </summary>
        /// <Updates>USERSTORY:396 - Updated to point to new DataLoad SP as per </Updates>
        /// <param name="parameters">The parameters for the student admission.</param>
        public void SubmitStudentAdmission(StudentAdmissionParameters parameters)
        {
            // Validate required fields
            try
            {
                if (string.IsNullOrWhiteSpace(parameters.Forename) || string.IsNullOrWhiteSpace(parameters.Surname) ||
                    string.IsNullOrWhiteSpace(parameters.AddressLine1) || string.IsNullOrWhiteSpace(parameters.PostalCode) ||
                    string.IsNullOrWhiteSpace(parameters.ParentForename) || string.IsNullOrWhiteSpace(parameters.ParentSurname) ||
                    string.IsNullOrWhiteSpace(parameters.ParentContactNumber) || parameters.DOB == null)
                {
                    KryptonMessageBox.Show("Please fill in all required fields.", "CSIMSHQ - Validation Error", KryptonMessageBoxButtons.OK, KryptonMessageBoxIcon.Warning, KryptonMessageBoxDefaultButton.Button3);
                    return;
                }

                using (var sqlConnection = new SqlConnection(connectionString))
                {
                    sqlConnection.Open();
                    using (var sqlCommand = new SqlCommand("admissions.INSERT_NEW_STUDENT_ADMISSION_SP_DEV", sqlConnection)
                    {
                        CommandType = CommandType.StoredProcedure
                    })
                    {
                        var sqlParameters = new (string, SqlDbType, object)[]
                        {
                            ("@AddressLine1", SqlDbType.NVarChar, parameters.AddressLine1),
                            ("@AddressLine2", SqlDbType.NVarChar, parameters.AddressLine2),
                            ("@AdmissionNotes", SqlDbType.NVarChar, parameters.AdmissionNotes),
                            ("@AdoptionFlag", SqlDbType.Bit, parameters.AdoptionFlag != 0 ? 1 : 0),
                            ("@BehaviourLevel", SqlDbType.NVarChar, parameters.BehaviourLevel),
                            ("@CanSchoolAdministerMeds", SqlDbType.Bit , parameters.CanSchoolAdministerMeds != 0 ? 1 : 0),
                            ("@CanWalkHome", SqlDbType.Int, parameters.CanWalkHome != 0 ? 1 : 0),
                            ("@County", SqlDbType.NVarChar, parameters.County),
                            ("@CreatedBy", SqlDbType.NVarChar, parameters.CreatedBy),
                            ("@CustodyAgreement", SqlDbType.Int, parameters.CustodyAgreement != 0 ? 1 : 0),
                            ("@DangerousStudent", SqlDbType.Int, parameters.DangerousStudent != 0 ? 1 : 0  ),
                            ("@DateOfBirth", SqlDbType.Date, parameters.DOB.ToShortDateString()),
                            ("@EmergencyCanPickUp", SqlDbType.Int, parameters.EmergencyCanPickUp != 0 ? 1 : 0),
                            ("@EmergencyContactName", SqlDbType.NVarChar, parameters.EmergencyContactName),
                            ("@EmergencyEmailAddress", SqlDbType.NVarChar, parameters.EmergencyEmailAddress),
                            ("@EmergencyRelationship", SqlDbType.NVarChar, parameters.EmergencyRelationship),
                            ("@EmergencyTelephoneNumber", SqlDbType.NVarChar, parameters.EmergencyTelephoneNumber),
                            ("@EmergencyWorkNumber", SqlDbType.NVarChar, parameters.EmergencyWorkNumber),
                            ("@Ethnicity", SqlDbType.NVarChar, parameters.Ethnicity),
                            ("@Forename", SqlDbType.NVarChar, parameters.Forename),
                            ("@Gender", SqlDbType.NVarChar, parameters.Gender),
                            ("@Middlename", SqlDbType.NVarChar, parameters.Middlename),
                            ("@ModeOfTransport", SqlDbType.NVarChar, parameters.ModeOfTransport),
                            ("@NameMediaAuth", SqlDbType.Int, parameters.NameMediaAuth != 0 ? 1 : 0),
                            ("@Nationality", SqlDbType.NVarChar, parameters.Nationality),
                            ("@ParentContactNumber", SqlDbType.NVarChar, parameters.ParentContactNumber),
                            ("@ParentalResponsibility", SqlDbType.Int, parameters.ParentalResponsibility != 0 ? 1 : 0),
                            ("@ParentEmailAddress", SqlDbType.NVarChar, parameters.ParentEmailAddress),
                            ("@ParentForename", SqlDbType.NVarChar, parameters.ParentForename),
                            ("@ParentsSeperated", SqlDbType.Int, parameters.ParentsSeperated != 0 ? 1 : 0),
                            ("@ParentSurname", SqlDbType.NVarChar, parameters.ParentSurname),
                            ("@ParentMedicalConsent", SqlDbType.Int, parameters.ParentMedicalConsent != 0 ? 1 : 0),
                            ("@PhotoLocation", SqlDbType.NVarChar, parameters.PhotoLocation),
                            ("@PhotoMediaAuth", SqlDbType.Int, parameters.PhotoMediaAuth != 0 ? 1 : 0),
                            ("@PostalCode", SqlDbType.NVarChar, parameters.PostalCode),
                            ("@PreferredName", SqlDbType.NVarChar, parameters.PreferredName),
                            ("@PreviousCustodyAgreement", SqlDbType.Int, parameters.PreviousCustodyAgreement != 0 ? 1 : 0),
                            ("@PrimaryLanguage", SqlDbType.NVarChar, parameters.PrimaryLanguage),
                            ("@Relationship", SqlDbType.NVarChar, parameters.Relationship),
                            ("@Religion", SqlDbType.NVarChar, parameters.Religion),
                            ("@SEN", SqlDbType.Bit, parameters.SEN != 0 ? 1 : 0),
                            ("@SeriousMedicalFlag", SqlDbType.Int, parameters.SeriousMedicalFlag != 0 ? 1 : 0),
                            ("@SocialServiceFlag", SqlDbType.Int, parameters.SocialServiceFlag != 0 ? 1 : 0),
                            ("@Surname", SqlDbType.NVarChar, parameters.Surname),
                            ("@YPOnAntiDep", SqlDbType.Int, parameters.YPOnAntiDep != 0 ? 1 : 0)
                        };

                        foreach (var (name, type, value) in sqlParameters)
                        {
                            sqlCommand.Parameters.Add(name, type).Value = value;
                        }

                        sqlCommand.ExecuteNonQuery();
                        KryptonMessageBox.Show("Student Admission has been submitted for review", "CSIMSHQ - Success", KryptonMessageBoxButtons.OK, KryptonMessageBoxIcon.Information, KryptonMessageBoxDefaultButton.Button3);
                    }
                }
            }
            catch (SqlException sqlEx)
            {
                KryptonMessageBox.Show("CSIMSHQ Encountered an error \n\n" + sqlEx.Message, "CSIMSHQ - Error", KryptonMessageBoxButtons.OK, KryptonMessageBoxIcon.Error, KryptonMessageBoxDefaultButton.Button3);
            }
            catch (Exception ex)
            {
                KryptonMessageBox.Show("CSIMSHQ Encountered an error \n\n" + ex.Message, "CSIMSHQ - Error", KryptonMessageBoxButtons.OK, KryptonMessageBoxIcon.Error, KryptonMessageBoxDefaultButton.Button3);
            }
        }

        /// <summary>
        /// Retrieves student admissions based on the search criteria and populates the provided DataGridView.
        /// </summary>
        /// <param name="KDataGridview">The DataGridView to populate with the search results.</param>
        /// <param name="Forename">The forename of the student to search for. If null or whitespace, it will be ignored in the search.</param>
        /// <param name="surname">The surname of the student to search for. If null or whitespace, it will be ignored in the search.</param>
        /// <param name="AdmissionType">The type of admission to search for. If null or whitespace, it will be ignored in the search.</param>
        /// <param name="AdmissionsStatus">The status of the admission to search for. If null or whitespace, it will be ignored in the search.</param>
        public void GetStudentAdmissionsForSearch(KryptonDataGridView KDataGridview, string Forename, string surname, string AdmissionType, string AdmissionsStatus)
        {
            SqlConnection sqlConnection = new SqlConnection(connectionString);

            try
            {
                sqlConnection.Open();

                using (SqlCommand sqlCommand = new SqlCommand("admissions.SELECT_STUDENT_ADMISSIONS_SEARCH_SP", sqlConnection))
                {
                    sqlCommand.CommandType = CommandType.StoredProcedure;
                    sqlCommand.Parameters.AddWithValue("@Forename", string.IsNullOrWhiteSpace(Forename) ? (object)DBNull.Value : Forename);
                    sqlCommand.Parameters.AddWithValue("@Surname", string.IsNullOrWhiteSpace(surname) ? (object)DBNull.Value : surname);
                    sqlCommand.Parameters.AddWithValue("@AdmissionType", string.IsNullOrWhiteSpace(AdmissionType) ? (object)DBNull.Value : AdmissionType);
                    sqlCommand.Parameters.AddWithValue("@AdmissionStatus", string.IsNullOrWhiteSpace(AdmissionsStatus) ? (object)DBNull.Value : AdmissionsStatus);

                    using (SqlDataAdapter adapter = new SqlDataAdapter(sqlCommand))
                    {
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        KDataGridview.DataSource = dt;
                    }
                    //bl
                    // Add Edit button column if it doesn't already exist
                    if (!KDataGridview.Columns.Contains("EditButton"))
                    {
                        DataGridViewButtonColumn editButtonColumn = new DataGridViewButtonColumn();
                        editButtonColumn.Name = "EditButton";
                        editButtonColumn.HeaderText = "Edit";
                        editButtonColumn.Text = "Edit Admissions";
                        editButtonColumn.UseColumnTextForButtonValue = true;
                        KDataGridview.Columns.Add(editButtonColumn);
                    }

                    // Add checkbox column if it doesn't already exist
                    if (!KDataGridview.Columns.Contains("SelectRow"))
                    {
                        DataGridViewCheckBoxColumn selectRowColumn = new DataGridViewCheckBoxColumn();
                        selectRowColumn.Name = "SelectRow";
                        selectRowColumn.HeaderText = "Select";
                        selectRowColumn.Width = 50;
                        selectRowColumn.TrueValue = true;
                        selectRowColumn.FalseValue = false;
                        selectRowColumn.IndeterminateValue = DBNull.Value;
                        KDataGridview.Columns.Add(selectRowColumn);
                    }

                    KDataGridview.AllowUserToAddRows = false;
                    foreach (DataGridViewColumn column in KDataGridview.Columns)
                    {
                        column.SortMode = DataGridViewColumnSortMode.NotSortable;
                        column.ReadOnly = column.Name != "SelectRow";
                    }
                    KDataGridview.AllowUserToOrderColumns = false;

                    // Auto size headers based on the data in the column and prevent user from resizing columns and rows
                    KDataGridview.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells;
                    KDataGridview.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
                    foreach (DataGridViewColumn column in KDataGridview.Columns)
                    {
                        column.Resizable = DataGridViewTriState.False;
                    }
                    KDataGridview.RowHeadersWidthSizeMode = DataGridViewRowHeadersWidthSizeMode.DisableResizing;
                }
            }
            catch (SqlException SQLException)
            {
                KryptonMessageBox.Show("CSIMSHQ Encountered an error \n\n" + SQLException.Message, "CSIMSHQ - Error", KryptonMessageBoxButtons.OK, KryptonMessageBoxIcon.Error, KryptonMessageBoxDefaultButton.Button3);
            }
            catch (Exception ex)
            {
                KryptonMessageBox.Show("CSIMSHQ Encountered an error \n\n" + ex.Message, "CSIMSHQ - Error", KryptonMessageBoxButtons.OK, KryptonMessageBoxIcon.Error, KryptonMessageBoxDefaultButton.Button3);
            }
            finally
            {
                sqlConnection.Close();
            }
        }

    }

} // End of AdmissionsData class

// End of CSIMS.BusinessLogic.DataLayer namespace


