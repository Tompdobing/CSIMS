using Krypton.Toolkit;
using Krypton.Toolkit.Suite.Extended.AdvancedDataGridView;
using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using CSIMS.BusinessLogic.SettingsManager;
using System.Linq;

namespace CSIMS.BusinessLogic.DataLayer
{
    /// <summary>
    /// Handles data operations related to student admissions.
    /// </summary>
    public class AdmissionsData
    {
        //private readonly string connectionString = ConfigurationManager.ConnectionStrings["SQLCon"].ConnectionString;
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



        /// Submits a student admission to the database.
        /// </summary>
        /// <param name="Forename">The forename of the student.</param>
        /// <param name="Surname">The surname of the student.</param>
        /// <param name="Gender">The gender of the student.</param>
        /// <param name="DOB">The date of birth of the student.</param>
        /// <param name="Nationality">The nationality of the student.</param>
        /// <param name="AddressLine1">The first line of the student's address.</param>
        /// <param name="AddressLine2">The second line of the student's address.</param>
        /// <param name="County">The county of the student's address.</param>
        /// <param name="Postcode">The postcode of the student's address.</param>
        /// <param name="ParentName">The name of the student's parent.</param>
        /// <param name="ParentRelationship">The relationship of the student's parent.</param>
        /// <param name="ParentalResponsibilty">Indicates if the student's parent has parental responsibility.</param>
        /// <param name="ParContactNumber">The contact number of the student's parent.</param>
        /// <param name="ParMobileNumber">The mobile number of the student's parent.</param>
        /// <param name="ParWorkNumber">The work number of the student's parent.</param>
        /// <param name="ParAddrLine1">The first line of the student's parent's address.</param>
        /// <param name="ParAddrLine2">The second line of the student's parent's address.</param>
        /// <param name="ParCounty">The county of the student's parent's address.</param>
        /// <param name="ParPostcode">The postcode of the student's parent's address.</param>
        /// <param name="PreviousSchool">The previous school of the student.</param>
        /// <param name="PointofContact">The point of contact for the student.</param>
        /// <param name="ContactNumber">The contact number for the student.</param>
        /// <param name="BehaviourLevel">The behavior level of the student.</param>
        /// <param name="Ethnicity">The ethnicity of the student.</param>
        /// <param name="LearningDifficulties">Indicates if the student has learning difficulties.</param>
        /// <param name="Religion">The religion of the student.</param>
        /// <param name="Transport">The mode of transport for the student.</param>
        /// <param name="CanWalkHome">Indicates if the student can walk home.</param>
        /// <param name="SocialServiceFlag">Indicates if the student has a social service flag.</param>
        /// <param name="ChildInNeedPlan">Indicates if the student has a child in need plan.</param>
        /// <param name="ParentsSeperated">Indicates if the student's parents are separated.</param>
        /// <param name="AdmissionNotes">The admission notes for the student.</param>
        /// <param name="MotherTongue">The mother tongue of the student.</param>
        public void SubmitStudentAdmission(KryptonTextBox Forename, KryptonTextBox Surname, KryptonComboBox Gender, KryptonDateTimePicker DOB,
                                   KryptonComboBox Nationality, KryptonTextBox AddressLine1, KryptonTextBox AddressLine2, KryptonTextBox County,
                                   KryptonTextBox Postcode, KryptonTextBox ParentName, KryptonComboBox ParentRelationship, KryptonCheckBox ParentalResponsibilty,
                                   KryptonTextBox ParContactNumber, KryptonTextBox ParMobileNumber, KryptonTextBox ParWorkNumber, KryptonTextBox ParAddrLine1,
                                   KryptonTextBox ParAddrLine2, KryptonTextBox ParCounty, KryptonTextBox ParPostcode, KryptonTextBox PreviousSchool, KryptonTextBox PointofContact,
                                   KryptonTextBox ContactNumber, KryptonComboBox BehaviourLevel, KryptonComboBox Ethnicity, KryptonCheckBox LearningDifficulties, KryptonComboBox Religion, KryptonComboBox Transport,
                                   KryptonCheckBox CanWalkHome, KryptonCheckBox SocialServiceFlag, KryptonCheckBox ChildInNeedPlan, KryptonCheckBox ParentsSeperated, KryptonTextBox AdmissionNotes,
                                   KryptonComboBox MotherTongue)
        {
            // Validate required fields
            var requiredTextFields = new[] { Forename, Surname, AddressLine1, AddressLine2, County, Postcode, ParentName, ParContactNumber, ParAddrLine1, ParAddrLine2, ParCounty, ParPostcode, PreviousSchool, PointofContact, ContactNumber };
            var requiredComboFields = new[] { Gender, Nationality, ParentRelationship, BehaviourLevel, Ethnicity, Transport };

            if (requiredTextFields.Any(field => field == null || string.IsNullOrWhiteSpace(field.Text)) ||
                requiredComboFields.Any(field => field == null || field.SelectedItem == null) ||
                DOB == null || DOB.Value == DateTime.MinValue)
            {
                KryptonMessageBox.Show("One or more fields are empty. Please check your input.", "Input Validation Error", KryptonMessageBoxButtons.OK, KryptonMessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (var sqlConnection = new SqlConnection(connectionString))
                {
                    sqlConnection.Open();
                    using (var sqlCommand = new SqlCommand("admissions.INSERT_NEW_STUDENT_ADMISSION_SP", sqlConnection)
                    {
                        CommandType = CommandType.StoredProcedure
                    })
                    {
                        var parameters = new (string, SqlDbType, object)[]
                        {
                            ("@AddressLine1", SqlDbType.NVarChar, AddressLine1.Text),
                            ("@AddressLine2", SqlDbType.NVarChar, AddressLine2.Text),
                            ("@AdmissionNotes", SqlDbType.NVarChar, AdmissionNotes.Text),
                            ("@BehaviourLevel", SqlDbType.Int, BehaviourLevel.SelectedIndex),
                            ("@CanWalkHome", SqlDbType.Int, CanWalkHome.Checked ? 1 : 0),
                            ("@ChildInNeedPlan", SqlDbType.Int, ChildInNeedPlan.Checked ? 1 : 0),
                            ("@County", SqlDbType.NVarChar, County.Text),
                            ("@CreatedBy", SqlDbType.NVarChar, "CSIMS.HQ"),
                            ("@DateOfBirth", SqlDbType.Date, DOB.Value),
                            ("@Ethnicity", SqlDbType.Int, Ethnicity.SelectedIndex),
                            ("@Forename", SqlDbType.NVarChar, Forename.Text),
                            ("@Gender", SqlDbType.Int, Gender.SelectedIndex),
                            ("@LearningDifficulties", SqlDbType.Int, LearningDifficulties.Checked ? 1 : 0),
                            ("@MiddleName", SqlDbType.NVarChar, ""),
                            ("@ModeOfTransport", SqlDbType.Int, Transport.SelectedIndex),
                            ("@MotherLanguage", SqlDbType.Int, MotherTongue.SelectedIndex),
                            ("@Nationality", SqlDbType.Int, Nationality.SelectedIndex),
                            ("@ParentAddressLine1", SqlDbType.NVarChar, ParAddrLine1.Text),
                            ("@ParentAddressLine2", SqlDbType.NVarChar, ParAddrLine2.Text),
                            ("@ParentContactNumber", SqlDbType.NVarChar, ParContactNumber.Text),
                            ("@ParentCounty", SqlDbType.NVarChar, ParCounty.Text),
                            ("@ParentMobileNumber", SqlDbType.NVarChar, ParMobileNumber.Text),
                            ("@ParentName", SqlDbType.NVarChar, ParentName.Text),
                            ("@ParentPostalCode", SqlDbType.NVarChar, ParPostcode.Text),
                            ("@ParentResponsibility", SqlDbType.Int, ParentalResponsibilty.Checked ? 1 : 0),
                            ("@Parentseperated", SqlDbType.Int, ParentsSeperated.Checked ? 1 : 0),
                            ("@ParentWorkNumber", SqlDbType.NVarChar, ParWorkNumber.Text),
                            ("@PointofContact", SqlDbType.NVarChar, PointofContact.Text),
                            ("@PostalCode", SqlDbType.NVarChar, Postcode.Text),
                            ("@PreviousSchool", SqlDbType.NVarChar, PreviousSchool.Text),
                            ("@relationship", SqlDbType.Int, ParentRelationship.SelectedIndex),
                            // ("@Religion", SqlDbType.Int, Religion.SelectedIndex), // Uncomment if Religion is required
                            ("@SchoolContactNumber", SqlDbType.NVarChar, ContactNumber.Text),
                            ("@SocialServiceFlag", SqlDbType.Int, SocialServiceFlag.Checked ? 1 : 0),
                            ("@Surname", SqlDbType.NVarChar, Surname.Text)
                        };

                        foreach (var (name, type, value) in parameters)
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

    }

} // End of AdmissionsData class

// End of CSIMS.BusinessLogic.DataLayer namespace


