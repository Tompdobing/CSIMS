using CSIMS.BusinessLogic.SettingsManager;
using CSIMS.BusinessLogic.Validator;
using Krypton.Toolkit;
using Krypton.Toolkit.Suite.Extended.AdvancedDataGridView;
using Krypton.Toolkit.Suite.Extended.Dialogs;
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
        private const string SQLExceptionMessage = "SQL Exception";
        private const string GeneralExceptionMessage = "General Exception";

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
                EntryValidator.HandleExceptionWithDialog(SQLException, SQLExceptionMessage, true, true);
               
            }
            catch (Exception ex)
            {
                EntryValidator.HandleExceptionWithDialog(ex, GeneralExceptionMessage, true, true);
               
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
                    EntryValidator.HandleExceptionWithDialog(SQLException, SQLExceptionMessage, true, true);
                }
                catch (Exception ex)
                {
                    EntryValidator.HandleExceptionWithDialog(ex, GeneralExceptionMessage, true, true);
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
                EntryValidator.HandleExceptionWithDialog(SQLException, SQLExceptionMessage, true, true);
            }
            catch (Exception ex)
            {
                EntryValidator.HandleExceptionWithDialog(ex, GeneralExceptionMessage, true, true);
            }
            finally
            {
                sqlConnection.Close();
            }
        }

        /// <summary>
        /// Submits a student admission to the database.
        /// </summary>
        /// <param name="parameters">The parameters for the student admission.</param>
        public void SubmitStudentAdmission(StudentAdmissionParameters parameters)
        {
            // Validate required fields
            if (string.IsNullOrWhiteSpace(parameters.FirstName) || string.IsNullOrWhiteSpace(parameters.LastName) ||
                string.IsNullOrWhiteSpace(parameters.AddressLine1) || string.IsNullOrWhiteSpace(parameters.PostalCode) ||
                string.IsNullOrWhiteSpace(parameters.ParentName) || string.IsNullOrWhiteSpace(parameters.PhoneNumber) ||
                parameters.DateOfBirth == default)
            {
                KryptonMessageBox.Show("Please fill in all required fields.", "CSIMSHQ - Validation Error", KryptonMessageBoxButtons.OK, KryptonMessageBoxIcon.Warning, KryptonMessageBoxDefaultButton.Button3);
                return;
            }

            try
            {
                using (var sqlConnection = new SqlConnection(connectionString))
                {
                    sqlConnection.Open();
                    using (var sqlCommand = new SqlCommand("admissions.INSERT_NEW_ADMISSION_MANUALLY_SP", sqlConnection)
                    {
                        CommandType = CommandType.StoredProcedure
                    })
                    {
                        var sqlParameters = new[]
                        {
                                new SqlParameter("@FirstName", SqlDbType.NVarChar) { Value = parameters.FirstName },
                                new SqlParameter("@MiddleName", SqlDbType.NVarChar) { Value = parameters.MiddleName },
                                new SqlParameter("@LastName", SqlDbType.NVarChar) { Value = parameters.LastName },
                                new SqlParameter("@DateOfBirth", SqlDbType.Date) { Value = parameters.DateOfBirth },
                                new SqlParameter("@Gender", SqlDbType.NVarChar) { Value = parameters.Gender },
                                new SqlParameter("@Nationality", SqlDbType.NVarChar) { Value = parameters.Nationality },
                                new SqlParameter("@ProposedStartDate", SqlDbType.Date) { Value = parameters.ProposedStartDate },
                                new SqlParameter("@ResidencyStatus", SqlDbType.NVarChar) { Value = parameters.ResidencyStatus },
                                new SqlParameter("@CreatedBy", SqlDbType.NVarChar) { Value = parameters.CreatedBy },
                                new SqlParameter("@AddressLine1", SqlDbType.NVarChar) { Value = parameters.AddressLine1 },
                                new SqlParameter("@AddressLine2", SqlDbType.NVarChar) { Value = parameters.AddressLine2 },
                                new SqlParameter("@City", SqlDbType.NVarChar) { Value = parameters.City },
                                new SqlParameter("@County", SqlDbType.NVarChar) { Value = parameters.County },
                                new SqlParameter("@PostalCode", SqlDbType.NVarChar) { Value = parameters.PostalCode },
                                new SqlParameter("@Country", SqlDbType.NVarChar) { Value = parameters.Country },
                                new SqlParameter("@ParentName", SqlDbType.NVarChar) { Value = parameters.ParentName },
                                new SqlParameter("@ParentAddress", SqlDbType.NVarChar) { Value = parameters.ParentAddress },
                                new SqlParameter("@RelationshipToApplicant", SqlDbType.NVarChar) { Value = parameters.RelationshipToApplicant },
                                new SqlParameter("@PhoneNumber", SqlDbType.NVarChar) { Value = parameters.PhoneNumber },
                                new SqlParameter("@EmailAddress", SqlDbType.NVarChar) { Value = parameters.EmailAddress },
                                new SqlParameter("@Occupation", SqlDbType.NVarChar) { Value = parameters.Occupation },
                                new SqlParameter("@EmployerName", SqlDbType.NVarChar) { Value = parameters.EmployerName },
                                new SqlParameter("@EmployerAddress", SqlDbType.NVarChar) { Value = parameters.EmployerAddress },
                                new SqlParameter("@ParentalResponsibility", SqlDbType.Int) { Value = parameters.ParentalResponsibility != 0 ? 1 : 0 },
                                new SqlParameter("@ParentsSeparated", SqlDbType.Int) { Value = parameters.ParentsSeperated != 0 ? 1 : 0 },
                                new SqlParameter("@SchoolName", SqlDbType.NVarChar) { Value = parameters.SchoolName },
                                new SqlParameter("@SchoolAddress", SqlDbType.NVarChar) { Value = parameters.SchoolAddress },
                                new SqlParameter("@LastKeyStageCompleted", SqlDbType.NVarChar) { Value = parameters.LastKeyStageCompleted },
                                new SqlParameter("@TargetGrade", SqlDbType.NVarChar) { Value = parameters.TargetGrade },
                                new SqlParameter("@AttendancePercentage", SqlDbType.Decimal) { Value = parameters.AttendancePercentage },
                                new SqlParameter("@ContactName", SqlDbType.NVarChar) { Value = parameters.ContactName },
                                new SqlParameter("@RelationshipToApplicantEC", SqlDbType.NVarChar) { Value = parameters.RelationshipToApplicantEC },
                                new SqlParameter("@ECPhoneNumber", SqlDbType.NVarChar) { Value = parameters.ECPhoneNumber },
                                new SqlParameter("@ECAlternatePhoneNumber", SqlDbType.NVarChar) { Value = parameters.ECAlternatePhoneNumber },
                                new SqlParameter("@ECContactAddress", SqlDbType.NVarChar) { Value = parameters.ECContactAddress }
                            };

                        sqlCommand.Parameters.AddRange(sqlParameters);
                        sqlCommand.ExecuteNonQuery();
                        KryptonMessageBox.Show("Student Admission has been submitted for review", "CSIMSHQ - Success", KryptonMessageBoxButtons.OK, KryptonMessageBoxIcon.Information, KryptonMessageBoxDefaultButton.Button3);
                    }
                }
            }
            catch (SqlException sqlEx)
            {
                EntryValidator.HandleExceptionWithDialog(sqlEx, SQLExceptionMessage, true, true);
            }
            catch (Exception ex)
            {
                EntryValidator.HandleExceptionWithDialog(ex, GeneralExceptionMessage, true, true);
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
                EntryValidator.HandleExceptionWithDialog(SQLException, SQLExceptionMessage, true, true);
            }
            catch (Exception ex)
            {
                EntryValidator.HandleExceptionWithDialog(ex, GeneralExceptionMessage, true, true);
            }
            finally
            {
                sqlConnection.Close();
            }
        }

        /// <summary>
        /// Adds notes from a data grid view to a database using a stored procedure.
        /// </summary>
        /// <param name="kryptonAdvanced">Represents a grid view containing rows of notes to be processed and added to the database.</param>
        public void AddNotesFromAdvancedDataGridView(KryptonAdvancedDataGridView kryptonAdvanced)
        {
            SqlConnection sqlConnection = new SqlConnection(connectionString);
            try
            {
                sqlConnection.Open();
                using (SqlCommand sqlCommand = new SqlCommand("admissions.INSERT_ADMISSION_APPLICATION_NOTES_SP", sqlConnection))
                {
                    sqlCommand.CommandType = CommandType.StoredProcedure;

                    foreach (DataGridViewRow row in kryptonAdvanced.Rows)
                    {
                        if (row.IsNewRow) continue;

                        var NoteText = row.Cells["NoteText"].Value;

                        sqlCommand.Parameters.Clear();

                        sqlCommand.Parameters.AddWithValue("@NoteText", NoteText ?? DBNull.Value);
                        sqlCommand.Parameters.AddWithValue("@CreatedBy", "CSIMS.HQ");
                        sqlCommand.Parameters.AddWithValue("@CreatedDate", "CSIMS.HQ");

                        sqlCommand.ExecuteNonQuery();
                    }
                    MessageBox.Show("success");
                }
            }
            catch (SqlException SQLException)
            {
                EntryValidator.HandleExceptionWithDialog(SQLException, SQLExceptionMessage, true, true);
            }
            catch (Exception ex)
            {
                EntryValidator.HandleExceptionWithDialog(ex, GeneralExceptionMessage, true, true);
            }
            finally
            {
                sqlConnection.Close();
            }
        }
    }



} // End of AdmissionsData class

// End of CSIMS.BusinessLogic.DataLayer namespace


