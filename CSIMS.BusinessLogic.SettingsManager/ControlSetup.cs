using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSIMS.BusinessLogic.SettingsManager
{
    public class ControlSetup
    {

        private string SQLConnectionString = ConfigurationManager.AppSettings["SQLConnection"];
        string connectionString = ConfigurationManager.ConnectionStrings["SQLCon"].ConnectionString;
        
        
        public void PopulateFormNames(Krypton.Toolkit.KryptonComboBox FormName)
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
                    FormName.Items.Add(sqlDataReader[0].ToString());

                }
                FormName.Items.Add("");
                FormName.Sorted = true;
            }
            catch (Exception)
            {

                throw;
            }
        }
    }
}
