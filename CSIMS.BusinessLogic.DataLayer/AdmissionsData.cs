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
        public void PopulateAdmissionstoDataGridView(KryptonAdvancedDataGridView dataGridView)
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
        /// Submits a student admission to the database.
        /// </summary>
        /// <param name="parameters">The parameters for the student admission.</param>
        public void SubmitStudentAdmission(StudentAdmissionParameters parameters)
        {
            // Validate required fields
            try
            {
                if (string.IsNullOrWhiteSpace(parameters.Forename.Text) || string.IsNullOrWhiteSpace(parameters.Surname.Text) ||
                    string.IsNullOrWhiteSpace(parameters.AddressLine1.Text) || string.IsNullOrWhiteSpace(parameters.PostalCode.Text) ||
                    string.IsNullOrWhiteSpace(parameters.ParentForename.Text) || string.IsNullOrWhiteSpace(parameters.ParentSurname.Text) ||
                    string.IsNullOrWhiteSpace(parameters.ParentContactNumber.Text) || parameters.DOB.Value == null)
                {
                    KryptonMessageBox.Show("Please fill in all required fields.", "CSIMSHQ - Validation Error", KryptonMessageBoxButtons.OK, KryptonMessageBoxIcon.Warning, KryptonMessageBoxDefaultButton.Button3);
                    return;
                }

                // Log control names and values
                Console.WriteLine("Forename: " + parameters.Forename.Name + " = " + parameters.Forename.Text);
                Console.WriteLine("Surname: " + parameters.Surname.Name + " = " + parameters.Surname.Text);
                Console.WriteLine("AddressLine1: " + parameters.AddressLine1.Name + " = " + parameters.AddressLine1.Text);
                Console.WriteLine("PostalCode: " + parameters.PostalCode.Name + " = " + parameters.PostalCode.Text);
                Console.WriteLine("ParentForename: " + parameters.ParentForename.Name + " = " + parameters.ParentForename.Text);
                Console.WriteLine("ParentSurname: " + parameters.ParentSurname.Name + " = " + parameters.ParentSurname.Text);
                Console.WriteLine("ParentContactNumber: " + parameters.ParentContactNumber.Name + " = " + parameters.ParentContactNumber.Text);
                Console.WriteLine("DOB: " + parameters.DOB.Name + " = " + parameters.DOB.Value);
                Console.WriteLine("Gender: " + parameters.Gender.Name + " = " + parameters.Gender.SelectedItem);

                using (var sqlConnection = new SqlConnection(connectionString))
                {
                    sqlConnection.Open();
                    using (var sqlCommand = new SqlCommand("admissions.INSERT_NEW_STUDENT_ADMISSION_SP", sqlConnection)
                    {
                        CommandType = CommandType.StoredProcedure
                    })
                    {
                        var sqlParameters = new (string, SqlDbType, object)[]
                        {
                            ("@AddressLine1", SqlDbType.NVarChar, parameters.AddressLine1.Text),
                            ("@AddressLine2", SqlDbType.NVarChar, parameters.AddressLine2.Text),
                            ("@AdmissionNotes", SqlDbType.NVarChar, parameters.AdmissionNotes.Text),
                            ("@AdoptionFlag", SqlDbType.Int, parameters.AdoptionFlag.Checked ? 1 : 0),
                            ("@BehaviourLevel", SqlDbType.NVarChar, parameters.BehaviourLevel.SelectedItem),
                            ("@CanSchoolAdministerMeds", SqlDbType.Int, parameters.CanSchoolAdministerMeds.Checked ? 1 : 0),
                            ("@CanWalkHome", SqlDbType.Int, parameters.CanWalkHome.Checked ? 1 : 0),
                            ("@County", SqlDbType.NVarChar, parameters.County.SelectedItem),
                            ("@CreatedBy", SqlDbType.NVarChar, parameters.CreatedBy.Text),
                            ("@CustodyAgreement", SqlDbType.Int, parameters.CustodyAgreement.Checked ? 1 : 0),
                            ("@DangerousStudent", SqlDbType.Int, parameters.DangerousStudent.Checked ? 1 : 0),
                            ("@DateOfBirth", SqlDbType.Date, parameters.DOB.Value.ToShortDateString()),
                            ("@EmergencyCanPickUp", SqlDbType.Int, parameters.EmergencyCanPickUp.Checked ? 1 : 0),
                            ("@EmergencyContactName", SqlDbType.NVarChar, parameters.EmergencyContactName.Text),
                            ("@EmergencyEmailAddress", SqlDbType.NVarChar, parameters.EmergencyEmailAddress.Text),
                            ("@EmergencyRelationship", SqlDbType.NVarChar, parameters.EmergencyRelationship.SelectedItem),
                            ("@EmergencyTelephoneNumber", SqlDbType.NVarChar, parameters.EmergencyTelephoneNumber.Text),
                            ("@EmergencyWorkNumber", SqlDbType.NVarChar, parameters.EmergencyWorkNumber.Text),
                            ("@Ethnicity", SqlDbType.NVarChar, parameters.Ethnicity.SelectedItem),
                            ("@Forename", SqlDbType.NVarChar, parameters.Forename.Text),
                            ("@Gender", SqlDbType.NVarChar, parameters.Gender.SelectedItem),
                            ("@Middlename", SqlDbType.NVarChar, parameters.Middlename.Text),
                            ("@ModeOfTransport", SqlDbType.NVarChar, parameters.ModeOfTransport.SelectedItem),
                            ("@NameMediaAuth", SqlDbType.Int, parameters.NameMediaAuth.Checked ? 1 : 0),
                            ("@Nationality", SqlDbType.NVarChar, parameters.Nationality.SelectedItem),
                            ("@ParentContactNumber", SqlDbType.NVarChar, parameters.ParentContactNumber.Text),
                            ("@ParentalResponsibility", SqlDbType.Int, parameters.ParentalResponsibility.Checked ? 1 : 0),
                            ("@ParentEmailAddress", SqlDbType.NVarChar, parameters.ParentEmailAddress.Text),
                            ("@ParentForename", SqlDbType.NVarChar, parameters.ParentForename.Text),
                            ("@ParentsSeperated", SqlDbType.Int, parameters.ParentsSeperated.Checked ? 1 : 0),
                            ("@ParentSurname", SqlDbType.NVarChar, parameters.ParentSurname.Text),
                            ("@ParentMedicalConsent", SqlDbType.Int, parameters.ParentMedicalConsent.Checked ? 1 : 0),
                            ("@PhotoLocation", SqlDbType.NVarChar, parameters.PhotoLocation),
                            ("@PhotoMediaAuth", SqlDbType.Int, parameters.PhotoMediaAuth.Checked ? 1 : 0),
                            ("@PostalCode", SqlDbType.NVarChar, parameters.PostalCode.Text),
                            ("@PreferredName", SqlDbType.NVarChar, parameters.PreferredName.Text),
                            ("@PreviousCustodyAgreement", SqlDbType.Int, parameters.PreviousCustodyAgreement.Checked ? 1 : 0),
                            ("@PrimaryLanguage", SqlDbType.NVarChar, parameters.PrimaryLanguage.Text),
                            ("@Relationship", SqlDbType.NVarChar, parameters.Relationship.SelectedItem),
                            ("@Religion", SqlDbType.NVarChar, parameters.Religion.SelectedItem),
                            ("@SEN", SqlDbType.Int, parameters.SEN.Checked ? 1 : 0),
                            ("@SeriousMedicalFlag", SqlDbType.Int, parameters.SeriousMedicalFlag.Checked ? 1 : 0),
                            ("@SocialServiceFlag", SqlDbType.Int, parameters.SocialServiceFlag.Checked ? 1 : 0),
                            ("@Surname", SqlDbType.NVarChar, parameters.Surname.Text),
                            ("@YPOnAntiDep", SqlDbType.Int, parameters.YPOnAntiDep.Checked ? 1 : 0)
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

        // Other methods...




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
                    //blank comment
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

                    KDataGridview.ReadOnly = true;
                    KDataGridview.AllowUserToAddRows = false;
                    foreach (DataGridViewColumn column in KDataGridview.Columns)
                    {
                        column.SortMode = DataGridViewColumnSortMode.NotSortable;
                    }
                    KDataGridview.AllowUserToOrderColumns = false;
                    KDataGridview.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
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


