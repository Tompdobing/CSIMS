using Krypton.Toolkit;
using Krypton.Toolkit.Suite.Extended.AdvancedDataGridView;
using System;
using System.Configuration;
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
        readonly string connectionString = ConfigurationManager.ConnectionStrings["SQLCon"].ConnectionString;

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
        public void SubmitStudentAdmission(KryptonTextBox surname, KryptonTextBox forename, KryptonComboBox Gender, KryptonDateTimePicker DOB,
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


    }
}