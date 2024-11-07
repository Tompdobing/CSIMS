using CSIMS.BusinessLogic.SettingsManager;
using Krypton.Toolkit;
using Krypton.Toolkit.Suite.Extended.Dialogs;
using System;

namespace CSIMS.CSIMSHQ
{
    public partial class CSIMSCreateUser : KryptonForm
    {
        #region Declarations
        private static readonly GlobalFormSetup GlobalFormSetup = new GlobalFormSetup();
        private static readonly localFormSetup localFormSetup = new localFormSetup();
        private string currentConnectionString;

        #endregion
        public CSIMSCreateUser()
        {
            InitializeComponent();
        }

        private void CSIMSCreateUser_Load(object sender, EventArgs e)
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
            GlobalFormSetup.DynamicFormSettings(this, "CSIMSHQ Create User : Classification: Confidential Restricted");
        }

        private void kryptonLabel1_Click(object sender, EventArgs e)
        {
            // Method intentionally left empty.
        }

        private void kryptonLabel5_Click(object sender, EventArgs e)
        {
            // Method intentionally left empty.
        }

        private void kryptonButton1_Click(object sender, EventArgs e)
        {
            // Method intentionally left empty.
        }
    }
}
