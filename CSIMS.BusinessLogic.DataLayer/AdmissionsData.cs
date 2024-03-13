using Krypton.Toolkit;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Krypton.Toolkit.Suite.Extended.AdvancedDataGridView;
using System.Windows.Forms;

namespace CSIMS.BusinessLogic.DataLayer
{
    /// <summary>
    /// Handles data operations related to student admissions.
    /// </summary>
    public class AdmissionsData
    {
        string connectionString = ConfigurationManager.ConnectionStrings["SQLCon"].ConnectionString;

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
            SqlConnection sqlConnection = new SqlConnection(connectionString);

            try
            {
                sqlConnection.Open();
                SqlCommand sqlCommand = new SqlCommand("admissions.INSERT_NEW_ADHOC_STUDENT_ADMISSIONS_SP", sqlConnection)
                {
                    CommandType = System.Data.CommandType.StoredProcedure
                };
                sqlCommand.Parameters.AddWithValue("@Forename", forename.Text);
                sqlCommand.Parameters.AddWithValue("@Surname", surname.Text);
                sqlCommand.Parameters.AddWithValue("@DOB", DOB.Value);
                sqlCommand.Parameters.AddWithValue("@Gender", Gender.SelectedItem);
                sqlCommand.Parameters.AddWithValue("@Device", Device.Text);
                sqlCommand.Parameters.AddWithValue("@Location", Location.Text);
                sqlCommand.Parameters.AddWithValue("@Telephone", TelephoneNumber.Text);
                if (main.CheckState == System.Windows.Forms.CheckState.Checked)
                {
                    sqlCommand.Parameters.AddWithValue("@Main", 1);
                }
                else
                {
                    sqlCommand.Parameters.AddWithValue("@Main", 0);
                }
                sqlCommand.Parameters.AddWithValue("@AddressLine1", AddrLine1.Text);
                sqlCommand.Parameters.AddWithValue("@AddressLine2", AddrLine2.Text);
                sqlCommand.Parameters.AddWithValue("@County", County.Text);
                sqlCommand.Parameters.AddWithValue("@PostalCode", postalCode.Text);
                sqlCommand.Parameters.AddWithValue("@CreatedBy ", "CSIMS.HQ");
                sqlCommand.Parameters.AddWithValue("@Notes", AdmissionsNotes.Text);
                SqlParameter sqlParameter = new SqlParameter("@AdmissionNumber", SqlDbType.NVarChar, 50);
                sqlParameter.Direction = ParameterDirection.Output;
                sqlCommand.Parameters.Add(sqlParameter);
                sqlCommand.ExecuteReader();
                string AdmissionNumber = (string)sqlParameter.Value;
                //string admissionNumber = sqlCommand.Parameters["@AdmissionNumber"].Value.ToString();
                KryptonMessageBox.Show("Student Admission has been submitted for review \n\n Admission Number:" + AdmissionNumber, "CSIMSHQ - Success", KryptonMessageBoxButtons.OK, KryptonMessageBoxIcon.Information, KryptonMessageBoxDefaultButton.Button3);
                //reset control back to blank
                
                forename.Text = "";
                surname.Text = "";
                DOB.Value = DateTime.Now;
                Gender.SelectedIndex = -1;
                Device.SelectedIndex = -1;
                Location.Text = "";
                TelephoneNumber.Text = "";
                main.CheckState = System.Windows.Forms.CheckState.Unchecked;
                AddrLine1.Text = "";
                AddrLine2.Text = "";
                County.Text = "";
                postalCode.Text = "";
                AdmissionsNotes.Text = "";

            }
            catch (SqlException SQLException)
            {
                KryptonMessageBox.Show("CSIMSHQ Encountered an error \n\n" + SQLException.Message, "CSIMSHQ - Error", KryptonMessageBoxButtons.OK, KryptonMessageBoxIcon.Error, KryptonMessageBoxDefaultButton.Button3);
                return;
            }
            catch(Exception ex)
            {
                KryptonMessageBox.Show("CSIMSHQ Encountered an error \n\n" + ex.Message, "CSIMSHQ - Error", KryptonMessageBoxButtons.OK, KryptonMessageBoxIcon.Error, KryptonMessageBoxDefaultButton.Button3);
                return;
            }
            finally
            {
                sqlConnection.Close();
            }

        }

        public void GetAllStudentAdmissions(KryptonAdvancedDataGridView dataGridView)
        {
            SqlConnection sqlConnection = new SqlConnection(connectionString);
            try
            {
                sqlConnection.Open();
              
                SqlCommand sqlCommand = new SqlCommand("admissions.SELECT_STUDENT_ADMISSIONS_SP", sqlConnection)
                {
                    CommandType = System.Data.CommandType.StoredProcedure
                };
                using (SqlDataAdapter adapter = new SqlDataAdapter(sqlCommand))
                {
                    DataTable customers = new DataTable();
                    adapter.Fill(customers);
                    dataGridView.DataSource = customers;
                }
                dataGridView.ReadOnly = true;
                dataGridView.AllowUserToAddRows = false;
                foreach (DataGridViewColumn column in dataGridView.Columns)
                {
                    column.SortMode = DataGridViewColumnSortMode.NotSortable;
                }
                dataGridView.AllowUserToOrderColumns = false;
                dataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            }
            catch (Exception)
            {
                //
                throw;
            }
        }
    }
    
}
