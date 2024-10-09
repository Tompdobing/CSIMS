using Krypton.Toolkit;
using Krypton.Toolkit.Suite.Extended.Forms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Krypton.Toolkit.Suite.Extended.Core;
using Krypton.Toolkit.Suite.Extended.Developer.Utilities;
using Krypton.Toolkit.Suite.Extended.Messagebox;
using CSIMS.BusinessLogic.SettingsManager;
using System.Configuration;
using System.Threading;


namespace CSIMS.CSIMSHQ
{
    /// <summary>
    /// Represents the CSIMS Login form.
    /// </summary>
    public partial class CSIMSLogin : KryptonForm
    {
        #region Declarations
        private static readonly GlobalFormSetup GlobalFormSetup = new GlobalFormSetup();
        private static readonly localFormSetup localFormSetup = new localFormSetup();
        private string currentConnectionString;

        #endregion

        /// <summary>
        /// Initializes a new instance of the <see cref="CSIMSLogin"/> class.
        /// </summary>
        public CSIMSLogin()
        {
            InitializeComponent();
            SecLoginBtn.Enabled = false; // Disable the button initially
        }

        /// <summary>
        /// Handles the form load event.
        /// </summary>
        /// <param name="sender">The object that raised the event.</param>
        /// <param name="e">The event arguments.</param>
        private void CSIMSLogin_Load(object sender, EventArgs e)
        {
            ExecuteFormLoad();
        }

        /// <summary>
        /// Executes the form load event.
        /// </summary>
        private void ExecuteFormLoad()
        {
            GlobalFormSetup.StaticFormSettings(this);
            localFormSetup.SetFormIcon(this);
            GlobalFormSetup.DynamicFormSettings(this, "CSIMSHQ Login : Classification: Confidential Restricted");
            SecLoginConnectionStringCmb.Items.Add("CSIMS : Production");
            SecLoginConnectionStringCmb.Items.Add("CSIMS : Development");
            
        }

        /// <summary>
        /// Handles the selected index changed event of the SecLoginConnectionStringCmb control.
        /// </summary>
        /// <param name="sender">The object that raised the event.</param>
        /// <param name="e">The event arguments.</param>
        private void KryptonComboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Method intentionally left empty.
        }

        /// <summary>
        /// Sets the global connection string.
        /// </summary>
        /// <param name="connectionString">The connection string to set.</param>
        private void SetGlobalConnectionString(string connectionString)
        {
            GlobalSettings.ConnectionString = connectionString;
            // Enable the button once the connection string is set
            SecLoginBtn.Enabled = true;
        }

        /// <summary>
        /// Handles the click event of the kryptonButton1 control.
        /// </summary>
        /// <param name="sender">The object that raised the event.</param>
        /// <param name="e">The event arguments.</param>
        private void kryptonButton1_Click(object sender, EventArgs e)
        {
            WelcomeHubb welcomeHubb = new WelcomeHubb();
            welcomeHubb.Show();
            Thread.Sleep(1000);
            this.Close();
        }

        /// <summary>
        /// Handles the selected value changed event of the kryptonComboBox1 control.
        /// </summary>
        /// <param name="sender">The object that raised the event.</param>
        /// <param name="e">The event arguments.</param>
        private void kryptonComboBox1_SelectedValueChanged(object sender, EventArgs e)
        {
            string selectedValue = SecLoginConnectionStringCmb.SelectedItem.ToString();
            if (selectedValue == "CSIMS : Production")
            {
                currentConnectionString = ConfigurationManager.ConnectionStrings["SQLCon"].ConnectionString;
            }
            else
            {
                currentConnectionString = ConfigurationManager.ConnectionStrings["Development"].ConnectionString;
            }

            // Set the connection string globally for the project
            SetGlobalConnectionString(currentConnectionString);
        }
    }
}
