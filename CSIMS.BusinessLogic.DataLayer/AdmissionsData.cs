using Krypton.Toolkit;
using Krypton.Toolkit.Suite.Extended.AdvancedDataGridView;
using Krypton.Toolkit.Suite.Extended.Data.Visualisation.ScottPlot;
using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Security.Cryptography.X509Certificates;
using System.Windows.Forms;
using static Microsoft.WindowsAPICodePack.Shell.PropertySystem.SystemProperties.System;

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
        /// <param name="AdmissionsNotes">The admissions notes for the student.</param>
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
            if (Forename == null || string.IsNullOrWhiteSpace(Forename.Text) ||
            Surname == null || string.IsNullOrWhiteSpace(Surname.Text) ||
            Gender == null || Gender.SelectedItem == null ||
            DOB == null || DOB.Value == DateTime.MinValue ||
            Nationality == null || Nationality.SelectedItem == null ||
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
            var sqlConnection = new SqlConnection(connectionString);
            try
                {
                    sqlConnection.Open();
                    SqlCommand sqlCommand = new SqlCommand("admissions.INSERT_NEW_STUDENT_ADMISSION_SP", sqlConnection)
                    {
                        CommandType = CommandType.StoredProcedure
                    };

                                              
                         sqlCommand.Parameters.Add("@AddressLine1", SqlDbType.NVarChar).Value = AddressLine1.Text;
                        sqlCommand.Parameters.Add("@AddressLine2", SqlDbType.NVarChar).Value = AddressLine2.Text;
                        sqlCommand.Parameters.Add("@AdmissionNotes", SqlDbType.NVarChar).Value = AdmissionNotes.Text;
                        sqlCommand.Parameters.Add("@BehaviourLevel", SqlDbType.Int).Value = BehaviourLevel.SelectedIndex;
                        sqlCommand.Parameters.Add("@CanWalkHome", SqlDbType.Int).Value = CanWalkHome.Checked ? 1 : 0;
                        sqlCommand.Parameters.Add("@ChildInNeedPlan", SqlDbType.Int).Value = ChildInNeedPlan.Checked ? 1 : 0;
                        sqlCommand.Parameters.Add("@County", SqlDbType.NVarChar).Value = County.Text;
                        sqlCommand.Parameters.Add("@CreatedBy", SqlDbType.NVarChar).Value = "CSIMS.HQ";
                        sqlCommand.Parameters.Add("@DateOfBirth", SqlDbType.Date).Value = DOB.Value;
                        sqlCommand.Parameters.Add("@Ethnicity", SqlDbType.Int).Value = Ethnicity.SelectedIndex;
                        sqlCommand.Parameters.Add("@Forename", SqlDbType.NVarChar).Value = Forename.Text;
                        sqlCommand.Parameters.Add("@Gender", SqlDbType.Int).Value = Gender.SelectedIndex;
                        sqlCommand.Parameters.Add("@LearningDifficulties", SqlDbType.Int).Value = LearningDifficulties.Checked ? 1 : 0;
                        sqlCommand.Parameters.Add("@MiddleName", SqlDbType.NVarChar).Value = "";
                        sqlCommand.Parameters.Add("@ModeOfTransport", SqlDbType.Int).Value = Transport.SelectedIndex;
                        sqlCommand.Parameters.Add("@MotherLanguage", SqlDbType.Int).Value = MotherTongue.SelectedIndex;
                        sqlCommand.Parameters.Add("@Nationality", SqlDbType.Int).Value = Nationality.SelectedIndex;
                        sqlCommand.Parameters.Add("@ParentAddressLine1", SqlDbType.NVarChar).Value = ParAddrLine1.Text;
                        sqlCommand.Parameters.Add("@ParentAddressLine2", SqlDbType.NVarChar).Value = ParAddrLine2.Text;
                        sqlCommand.Parameters.Add("@ParentContactNumber", SqlDbType.NVarChar).Value = ParContactNumber.Text;
                        sqlCommand.Parameters.Add("@ParentCounty", SqlDbType.NVarChar).Value = ParCounty.Text;
                        sqlCommand.Parameters.Add("@ParentMobileNumber", SqlDbType.NVarChar).Value = ParMobileNumber.Text;
                        sqlCommand.Parameters.Add("@ParentName", SqlDbType.NVarChar).Value = ParentName.Text;
                        sqlCommand.Parameters.Add("@ParentPostalCode", SqlDbType.NVarChar).Value = ParPostcode.Text;
                        sqlCommand.Parameters.Add("@ParentResponsibility", SqlDbType.Int).Value = ParentalResponsibilty.Checked ? 1 : 0;
                        sqlCommand.Parameters.Add("@Parentseperated", SqlDbType.Int).Value = ParentsSeperated.Checked ? 1 : 0;
                        sqlCommand.Parameters.Add("@ParentWorkNumber", SqlDbType.NVarChar).Value = ParWorkNumber.Text;
                        sqlCommand.Parameters.Add("@PointofContact", SqlDbType.NVarChar).Value = PointofContact.Text;
                        sqlCommand.Parameters.Add("@PostalCode", SqlDbType.NVarChar).Value = Postcode.Text;
                        sqlCommand.Parameters.Add("@PreviousSchool", SqlDbType.NVarChar).Value = PreviousSchool.Text;
                        sqlCommand.Parameters.Add("@relationship", SqlDbType.Int).Value = ParentRelationship.SelectedIndex;
                        //sqlCommand.Parameters.Add("@Religion", SqlDbType.Int).Value = Religion.SelectedIndex;
                        sqlCommand.Parameters.Add("@SchoolContactNumber", SqlDbType.NVarChar).Value = ContactNumber.Text;
                        sqlCommand.Parameters.Add("@SocialServiceFlag", SqlDbType.Int).Value = SocialServiceFlag.Checked ? 1 : 0;
                        sqlCommand.Parameters.Add("@Surname", SqlDbType.NVarChar).Value = Surname.Text;
                        sqlCommand.ExecuteReader();


                KryptonMessageBox.Show($"Student Admission has been submitted for review", "CSIMSHQ - Success", KryptonMessageBoxButtons.OK, KryptonMessageBoxIcon.Information, KryptonMessageBoxDefaultButton.Button3);
                        
                    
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
          

        } // End of SubmitStudentAdmission method

    } // End of AdmissionsData class

} // End of CSIMS.BusinessLogic.DataLayer namespace


