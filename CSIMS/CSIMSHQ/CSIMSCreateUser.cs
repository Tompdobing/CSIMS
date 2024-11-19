using CSIMS.BusinessLogic.DataLayer;
using CSIMS.BusinessLogic.SettingsManager;
using Krypton.Toolkit;
using System;

namespace CSIMS.CSIMSHQ
{
    public partial class CSIMSCreateUser : KryptonForm
    {
        #region Declarations

        private static readonly AdmissionsData admissionData = new AdmissionsData();
        private static readonly ControlSetup controlSetup = new ControlSetup();
        private static readonly GlobalFormSetup GlobalFormSetup = new GlobalFormSetup();
        private static readonly localFormSetup localFormSetup = new localFormSetup();
        #endregion Declarations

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
            GlobalFormSetup.DynamicFormSettings(this, "CSIMSHQ Create User");
        }

        private void kryptonButton1_Click(object sender, EventArgs e)
        {
            // Method intentionally left empty.
        }

        private void kryptonLabel1_Click(object sender, EventArgs e)
        {
            // Method intentionally left empty.
        }

        private void kryptonLabel5_Click(object sender, EventArgs e)
        {
            // Method intentionally left empty.
        }

        private void kryptonTextBox2_TextChanged(object sender, EventArgs e)
        {

        }
    }
}