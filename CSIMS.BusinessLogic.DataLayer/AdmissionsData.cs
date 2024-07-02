using Krypton.Toolkit;
using Krypton.Toolkit.Suite.Extended.AdvancedDataGridView;
using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using static CSIMS.BusinessLogic.DataLayer.StudentAdmissionsConstructor;

namespace CSIMS.BusinessLogic.DataLayer
{
    /// <summary>
    /// Handles data operations related to student admissions.
    /// </summary>
    public class AdmissionsData
    {
        private readonly string connectionString = ConfigurationManager.ConnectionStrings["SQLCon"].ConnectionString;

        /// <summary>
        /// Submits a new student admission to the database.
        /// </summary>
        /// <param name="surname">The surname of the student.</param>
        /// <param name="forename">The forename of the student.</param>
        /// <param name="Gender">The gender of the student.</param>
        /// <param name="DOB">The date of birth of the student.</param>
        /// <param name="Device">The device type of the student.</param>
        /// <param name="Location">The location of the student.</param>
        /// <param name="TelephoneNumber">The telephone number of the student.</param>
        /// <param name="main">Indicates whether the student is a main student.</param>
        /// <param name="AddrLine1">The first line of the student's address.</param>
        /// <param name="AddrLine2">The second line of the student's address.</param>
        /// <param name="County">The county of the student's address.</param>
        /// <param name="postalCode">The postal code of the student's address.</param>
        public void VOIDSubmitStudentAdmission(KryptonTextBox surname, KryptonTextBox forename, KryptonComboBox Gender, KryptonDateTimePicker DOB,
                                    KryptonComboBox Device, KryptonTextBox Location, KryptonTextBox TelephoneNumber, KryptonCheckBox main,
                                    KryptonTextBox AddrLine1, KryptonTextBox AddrLine2, KryptonTextBox County, KryptonTextBox postalCode,
                                    KryptonTextBox AdmissionsNotes)
        {
            using (SqlConnection sqlConnection = new SqlConnection(connectionString))
            {
                try
                {
                    sqlConnection.Open();

                    using (SqlCommand sqlCommand = new SqlCommand("admissions.INSERT_NEW_ADHOC_STUDENT_ADMISSIONS_SP", sqlConnection))
                    {
                        sqlCommand.CommandType = CommandType.StoredProcedure;
                        sqlCommand.Parameters.AddWithValue("@Forename", forename.Text);
                        sqlCommand.Parameters.AddWithValue("@Surname", surname.Text);
                        sqlCommand.Parameters.AddWithValue("@DOB", DOB.Value);
                        sqlCommand.Parameters.AddWithValue("@Gender", Gender.SelectedItem);
                        sqlCommand.Parameters.AddWithValue("@Device", Device.Text);
                        sqlCommand.Parameters.AddWithValue("@Location", Location.Text);
                        sqlCommand.Parameters.AddWithValue("@Telephone", TelephoneNumber.Text);
                        sqlCommand.Parameters.AddWithValue("@Main", main.CheckState == CheckState.Checked ? 1 : 0);
                        sqlCommand.Parameters.AddWithValue("@AddressLine1", AddrLine1.Text);
                        sqlCommand.Parameters.AddWithValue("@AddressLine2", AddrLine2.Text);
                        sqlCommand.Parameters.AddWithValue("@County", County.Text);
                        sqlCommand.Parameters.AddWithValue("@PostalCode", postalCode.Text);
                        sqlCommand.Parameters.AddWithValue("@CreatedBy ", "CSIMS.HQ");
                        sqlCommand.Parameters.AddWithValue("@Notes", AdmissionsNotes.Text);

                        var sqlParameter = new SqlParameter("@AdmissionNumber", SqlDbType.NVarChar, 50)
                        {
                            Direction = ParameterDirection.Output
                        };

                        sqlCommand.Parameters.Add(sqlParameter);
                        sqlCommand.ExecuteNonQuery();
                        var AdmissionNumber = (string)sqlParameter.Value;
                        KryptonMessageBox.Show($"Student Admission has been submitted for review \n\n Admission Number: {AdmissionNumber}", "CSIMSHQ - Success", KryptonMessageBoxButtons.OK, KryptonMessageBoxIcon.Information, KryptonMessageBoxDefaultButton.Button3);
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

            // reset control back to blank
            forename.Text = "";
            surname.Text = "";
            DOB.Value = DateTime.Now;
            Gender.SelectedIndex = -1;
            Device.SelectedIndex = -1;
            Location.Text = "";
            TelephoneNumber.Text = "";
            main.CheckState = CheckState.Unchecked;
            AddrLine1.Text = "";
            AddrLine2.Text = "";
            County.Text = "";
            postalCode.Text = "";
            AdmissionsNotes.Text = "";
        }

        /// <summary>
        /// Retrieves all student admissions from the database and displays them in the provided DataGridView.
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
            //return dt;
        }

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

                //dataGridView.ReadOnly = true;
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

        private bool ValidateAdmissionDetails(StudentAdmissionsConstructor details)
        {
            var properties = details.GetType().GetProperties();
            foreach (var property in properties)
            {
                var value = property.GetValue(details);
                switch (value)
                {
                    case KryptonTextBox Forename when string.IsNullOrWhiteSpace(Forename.Text):
                    case KryptonTextBox Surname when string.IsNullOrWhiteSpace(Surname.Text):
                    case KryptonComboBox Gender when Gender.SelectedItem == null:
                    case KryptonDateTimePicker dOB when dOB.Value == DateTime.MinValue:
                    case KryptonComboBox Nationality when Nationality.SelectedItem == null:
                    case KryptonTextBox AddressLine1 when string.IsNullOrWhiteSpace(AddressLine1.Text):
                    case KryptonTextBox AddressLine2 when string.IsNullOrWhiteSpace(AddressLine2.Text):
                    case KryptonTextBox County when string.IsNullOrWhiteSpace(County.Text):
                    case KryptonTextBox Postcode when string.IsNullOrWhiteSpace(Postcode.Text):
                    case KryptonTextBox ParentName when string.IsNullOrWhiteSpace(ParentName.Text):
                    case KryptonComboBox ParentRelationship when ParentRelationship.SelectedItem == null:
                    case KryptonTextBox ParContactNumber when string.IsNullOrWhiteSpace(ParContactNumber.Text):
                    case KryptonTextBox ParMobileNumber when string.IsNullOrWhiteSpace(ParMobileNumber.Text):
                    case KryptonTextBox ParWorkNumber when string.IsNullOrWhiteSpace(ParWorkNumber.Text):
                    case KryptonTextBox ParAddrLine1 when string.IsNullOrWhiteSpace(ParAddrLine1.Text):
                    case KryptonTextBox ParAddrLine2 when string.IsNullOrWhiteSpace(ParAddrLine2.Text):
                    case KryptonTextBox ParCounty when string.IsNullOrWhiteSpace(ParCounty.Text):
                    case KryptonTextBox ParPostcode when string.IsNullOrWhiteSpace(ParPostcode.Text):
                    case KryptonTextBox PreviousSchool when string.IsNullOrWhiteSpace(PreviousSchool.Text):
                    case KryptonTextBox PointofContact when string.IsNullOrWhiteSpace(PointofContact.Text):
                    case KryptonTextBox ContactNumber when string.IsNullOrWhiteSpace(ContactNumber.Text):
                    case KryptonComboBox BehaviourLevel when BehaviourLevel.SelectedItem == null:
                    case KryptonComboBox Ethnicity when Ethnicity.SelectedItem == null:
                    case KryptonComboBox Transport when Transport.SelectedItem == null:
                     // Assuming DateTime.MinValue is your uninitialized state
                        //KryptonMessageBox.Show($"The field {property.Name} is required.", "Input Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return false;
                }
            }
            return true;
        }

        public void SubmitStudentAdmission(KryptonTextBox Forename, KryptonTextBox Surname, KryptonComboBox Gender, KryptonDateTimePicker dOB,
                                            KryptonComboBox Nationality, KryptonTextBox AddressLine1, KryptonTextBox AddressLine2, KryptonTextBox County,
                                            KryptonTextBox Postcode, KryptonTextBox ParentName, KryptonComboBox ParentRelationship, KryptonCheckBox ParentalResponsibilty,
                                            KryptonTextBox ParContactNumber, KryptonTextBox ParMobileNumber, KryptonTextBox ParWorkNumber, KryptonTextBox ParAddrLine1,
                                            KryptonTextBox ParAddrLine2, KryptonTextBox ParCounty, KryptonTextBox ParPostcode, KryptonTextBox PreviousSchool, KryptonTextBox PointofContact,
                                            KryptonTextBox ContactNumber, KryptonComboBox BehaviourLevel, KryptonComboBox Ethnicity, KryptonCheckBox LearningDifficulties, KryptonComboBox Transport,
                                            KryptonCheckBox CanWalkHome, KryptonCheckBox SocialServiceFlag, KryptonCheckBox ChildInNeedPlan, KryptonCheckBox ParentsSeperated, KryptonTextBox AdmissionNotes)
        {
            if (Forename == null || string.IsNullOrWhiteSpace(Forename.Text) ||
            Surname == null || string.IsNullOrWhiteSpace(Surname.Text) ||
            Gender == null || Gender.SelectedItem == null ||
            dOB == null || dOB.Value == DateTime.MinValue || // Assuming DateTime.MinValue is your uninitialized state
            Nationality == null || string.IsNullOrWhiteSpace(Nationality.Text) ||
            AddressLine1 == null || string.IsNullOrWhiteSpace(AddressLine1.Text) ||
            AddressLine2 == null || string.IsNullOrWhiteSpace(AddressLine2.Text) ||
            County == null || string.IsNullOrWhiteSpace(County.Text) ||
            Postcode == null || string.IsNullOrWhiteSpace(Postcode.Text) ||
            ParentName == null || string.IsNullOrWhiteSpace(ParentName.Text) ||
            ParentRelationship == null || string.IsNullOrWhiteSpace(ParentRelationship.Text) ||
            ParContactNumber == null || string.IsNullOrWhiteSpace(ParContactNumber.Text) ||
            ParAddrLine1 == null || string.IsNullOrWhiteSpace(ParAddrLine1.Text) ||
            ParAddrLine2 == null || string.IsNullOrWhiteSpace(ParAddrLine2.Text) ||
            ParCounty == null || string.IsNullOrWhiteSpace(ParCounty.Text) ||
            ParPostcode == null || string.IsNullOrWhiteSpace(ParPostcode.Text) ||
            PreviousSchool == null || string.IsNullOrWhiteSpace(PreviousSchool.Text) ||
            PointofContact == null || string.IsNullOrWhiteSpace(PointofContact.Text) ||
            ContactNumber == null || string.IsNullOrWhiteSpace(ContactNumber.Text) ||
            BehaviourLevel == null || string.IsNullOrWhiteSpace(BehaviourLevel.Text) ||
            Ethnicity == null || string.IsNullOrWhiteSpace(Ethnicity.Text) ||
            Transport == null || string.IsNullOrWhiteSpace(Transport.Text))
            {
                KryptonMessageBox.Show("One or more fields are empty. Please check your input.", "Input Validation Error", KryptonMessageBoxButtons.OK, KryptonMessageBoxIcon.Warning);
                return; // Exit the method if validation fails
            }
            MessageBox.Show("Pass");

        }
        //private void SubmitStudentAdmission(StudentAdmissionDetails admissionDetails)
        //{
        //    if (!ValidateAdmissionDetails(admissionDetails))
        //    {
        //        KryptonMessageBox.Show("One or more fields are empty. Please check your input.", "Input Validation Error", KryptonMessageBoxButtons.OK, KryptonMessageBoxIcon.Warning);
        //        return; // Exit the method if validation fails
        //    }
        //    KryptonMessageBox.Show("VALID", "Input Validation VALID", KryptonMessageBoxButtons.OK, KryptonMessageBoxIcon.Information);
        //    // Proceed with the rest of the method if validation passes
        //}


    }
}