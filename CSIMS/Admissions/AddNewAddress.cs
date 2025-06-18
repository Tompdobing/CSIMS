using CSIMS.BusinessLogic.SettingsManager;
using CSIMS.Utilities;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Krypton.Toolkit;
using System.Drawing.Drawing2D;

namespace CSIMS.Admissions
{
    public partial class AddNewAddress : BaseForm
    {
        #region Declarations
        private static readonly GlobalFormSetup GlobalFormSetup = new GlobalFormSetup();
        private static readonly localFormSetup localFormSetup = new localFormSetup();
        #endregion
        public AddNewAddress()
        {
            InitializeComponent();

            // DoubleBuffered and Paint event now handled by BaseForm.
            // Remove any Paint event subscription here.
            FormLoad();
        }

        private void FormLoad()
        {
            GlobalFormSetup.StaticFormSettings(this);
            GlobalFormSetup.DynamicFormSettings(this, "New Address");
            localFormSetup.SetFormIcon(this);

            // Wire up TextChanged for each required textbox
            Adm_stu_apprtmnt_txt.TextChanged += RequiredTextBox_TextChanged;
            Adm_stu_housenmb_txt.TextChanged += RequiredTextBox_TextChanged;
            Adm_stu_addaddrCity_txt.TextChanged += RequiredTextBox_TextChanged;
            Adm_stu_addaddrPostCode_txt.TextChanged += RequiredTextBox_TextChanged;
          
        }

        private void AddNewAddress_Load(object sender, EventArgs e)
        {

        }

        private void RequiredTextBox_TextChanged(object sender, EventArgs e)
        {
            var tb = sender as KryptonTextBox;
            if (tb != null)
            {
                tb.StateCommon.Back.Color1 = PaletteManager.Instance.GlobalPalette.InputControlStyles.InputControlCommon.StateCommon.Back.Color1;
                // If you use Color2, reset it as well:
                // tb.StateCommon.Back.Color2 = PaletteManager.Instance.GlobalPalette.InputControlStyles.InputControlCommon.StateCommon.Back.Color2;
            }
        }

        /// <summary>
        /// Validates required fields and highlights empty ones in red.
        /// </summary>
        /// <returns>True if all required fields are filled, otherwise false.</returns>
        private bool ValidateRequiredFields()
        {
            bool allValid = true;

            // List of required KryptonTextBox controls (add or remove as needed)
            KryptonTextBox[] requiredTextBoxes = new KryptonTextBox[]
            {
            Adm_stu_apprtmnt_txt,
            Adm_stu_housenmb_txt,
            Adm_stu_addaddrCity_txt,
            Adm_stu_addaddrPostCode_txt
                // Add more if needed, but do NOT include the "Bib Required" control
            };

            foreach (var tb in requiredTextBoxes)
            {
                if (string.IsNullOrWhiteSpace(tb.Text))
                {
                    tb.StateCommon.Back.Color1 = Color.Red;
                    // tb.StateCommon.Back.Color2 = Color.Red;
                    allValid = false;
                }
                else
                {
                    // Reset to palette color if valid
                    tb.StateCommon.Back.Color1 = PaletteManager.Instance.GlobalPalette.InputControlStyles.InputControlCommon.StateCommon.Back.Color1;
                    //tb.StateCommon.Back.Color2 = PaletteManager.Instance.GlobalPalette.InputControlStyles.InputControlCommon.StateCommon.Back.Color2;
                }
            }

            return allValid;
        }

        private void toolStripButton1_Click(object sender, EventArgs e)
        {
            if (!ValidateRequiredFields())
            {
                MessageBox.Show("Please fill in all required fields.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            // Proceed with save logic
        }

        private void ResetControl()
        {

            Controls.Clear();
            InitializeComponent();
            FormLoad(); 
        }

        private void toolStripButton2_Click(object sender, EventArgs e)
        {
            ResetControl();
        }

        private void AdmiDetCitytxt_TextChanged(object sender, EventArgs e)
        {

        }

        private void kryptonPanel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
