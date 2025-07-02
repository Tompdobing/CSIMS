using CSIMS.BusinessLogic.SettingsManager;
using Krypton.Toolkit;
using System;
using System.Configuration;
using CSIMS.BusinessLogic.SecurityManager;
using System.Windows;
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
        private static  PasswordHelper passwordHelper = new PasswordHelper();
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
            GlobalFormSetup.DynamicFormSettings(this, "CSIMSHQ Login");
            SecLoginConnectionStringCmb.Items.Add("CSIMS : Production");
            SecLoginConnectionStringCmb.Items.Add("CSIMS : Development");
            SecLoginPasswordTxt.UseSystemPasswordChar = true;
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
        private void SecLoginBtn_Click(object sender, EventArgs e)
        {
            // Method intentionally left empty.
        }

        /// <summary>
        /// Handles the selected value changed event of the kryptonComboBox1 control.
        /// </summary>
        /// <param name="sender">The object that raised the event.</param>
        /// <param name="e">The event arguments.</param>
        /// <remarks>"Created to fix but 361"</remarks>
        private void kryptonComboBox1_SelectedValueChanged(object sender, EventArgs e)
        {
            string selectedValue = SecLoginConnectionStringCmb.SelectedItem.ToString();
            if (selectedValue == "CSIMS : Development")
            {
                currentConnectionString = ConfigurationManager.ConnectionStrings["Development"].ConnectionString;
            }
            else
            {
                currentConnectionString = ConfigurationManager.ConnectionStrings["Production"].ConnectionString;
            }

            // Set the connection string globally for the project
            SetGlobalConnectionString(currentConnectionString);
        }

        private void SecLoginBtn_Click_1(object sender, EventArgs e)
        {
            WelcomeHubb welcomeHubb = new WelcomeHubb();
            welcomeHubb.Show();
            this.Close();
        }

        private void SecCancelBtn_Click(object sender, EventArgs e)
        {
            MessageBox.Show(PasswordHelper.EncryptPassword(SecLoginPasswordTxt.Text));
        }
    }
}


