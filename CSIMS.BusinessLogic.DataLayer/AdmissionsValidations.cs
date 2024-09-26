using Krypton.Toolkit;
using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace CSIMS.BusinessLogic.DataLayer
{
    public class AdmissionsValidations
    {
        string connectionString = ConfigurationManager.ConnectionStrings["SQLCon"].ConnectionString;

        /// <summary>
        /// Checks for duplicate submissions in the admissions.
        /// </summary>
        /// <param name="LegalForename">The legal forename of the student.</param>
        /// <param name="LegalSurname">The legal surname of the student.</param>
        /// <returns>True if a duplicate submission is found, otherwise false.</returns>
        public bool CheckForDuplicateSubmissions(KryptonTextBox LegalForename, KryptonTextBox LegalSurname)
        {
            if (string.IsNullOrWhiteSpace(LegalForename.Text) || string.IsNullOrWhiteSpace(LegalSurname.Text))
            {
                KryptonMessageBox.Show("You must provide a forename and surname", "CSIMSHQ - Error", KryptonMessageBoxButtons.OK, KryptonMessageBoxIcon.Error, KryptonMessageBoxDefaultButton.Button3);
                return false;
            }

            SqlConnection sqlConnection = new SqlConnection(connectionString);
            try
            {
                sqlConnection.Open();
                SqlCommand sqlCommand = new SqlCommand("admissions.SELECT_DUPLICATE_ADHOC_ADMISSIONS_SP", sqlConnection)
                {
                    CommandType = CommandType.StoredProcedure
                };
                sqlCommand.Parameters.AddWithValue("@LegalForename", LegalForename.Text);
                sqlCommand.Parameters.AddWithValue("@LegalSurname", LegalSurname.Text);
                SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
                if (sqlDataReader.Read())
                {
                    string message = "Caution! \n\nA student admission with a similar name already exists. Please check this is not a duplicate admission before continuing\n\n Would you like to continue?";
                    string title = "CSIMSHQ - Warning";
                    DialogResult dialogResult = KryptonMessageBox.Show(message, title, KryptonMessageBoxButtons.YesNo, KryptonMessageBoxIcon.Warning, KryptonMessageBoxDefaultButton.Button1);

                    if (dialogResult == DialogResult.Yes)
                    {
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                }
                else
                {
                    return true;
                }
            }
            catch (SqlException SQLException)
            {
                KryptonMessageBox.Show("CSIMSHQ Encountered an error \n\n" + SQLException.Message, "CSIMSHQ - Error", KryptonMessageBoxButtons.OK, KryptonMessageBoxIcon.Error, KryptonMessageBoxDefaultButton.Button3);
                return false;
            }
            catch (Exception ex)
            {
                KryptonMessageBox.Show("CSIMSHQ Encountered an error \n\n" + ex.Message, "CSIMSHQ - Error", KryptonMessageBoxButtons.OK, KryptonMessageBoxIcon.Error, KryptonMessageBoxDefaultButton.Button3);
                return false;
            }
            finally
            {
                sqlConnection.Close();
            }
        }

        /// <summary>
        /// Validates if the given string is a valid UK postcode.
        /// </summary>
        /// <param name="postcode">The string to validate.</param>
        /// <returns>True if the string is a valid UK postcode, otherwise false.</returns>
        public bool IsValidUKPostcode(string postcode)
        {
            string pattern = @"^\s*[A-Z]{2}[1-9]{1,2}\s*[1-9][A-Z]{2}\s*$";
            Regex regex = new Regex(pattern, RegexOptions.IgnoreCase);
            return regex.IsMatch(postcode);
        }
    }
}
