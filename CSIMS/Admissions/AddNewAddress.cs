using CSIMS.BusinessLogic.DataLayer;
using CSIMS.BusinessLogic.SettingsManager;
using CSIMS.BusinessLogic.Validator;
using CSIMS.Utilities;
using Krypton.Toolkit;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CSIMS.Admissions
{
    public partial class AddNewAddress : BaseForm
    {
        #region Declarations
        private static readonly GlobalFormSetup GlobalFormSetup = new GlobalFormSetup();
        private static readonly localFormSetup localFormSetup = new localFormSetup();
        private readonly ControlSetup controlSetup = new ControlSetup(); // Added instance of ControlSetup
        private static readonly EntryValidator entryValidator = new EntryValidator(); // Added instance of EntryValidator
        public AddressDto AddressResult { get; private set; }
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

            adm_stu_street_txt.TextChanged += RequiredTextBox_TextChanged;
            Adm_stu_housenmb_txt.TextChanged += RequiredTextBox_TextChanged;
            Adm_stu_addaddrCity_txt.TextChanged += RequiredTextBox_TextChanged;
            Adm_stu_addaddrPostCode_txt.TextChanged += RequiredTextBox_TextChanged;

            Adm_stu_addaddrcountr_cmb.SelectedIndexChanged += RequiredComboBox_SelectedIndexChanged;
            adm_stud_new_AddrType_cmd.SelectedIndexChanged += RequiredComboBox_SelectedIndexChanged;

            controlSetup.PopulateAdmissionsAddressComboboxes(adm_stud_new_AddrType_cmd);
        }

        private void AddNewAddress_Load(object sender, EventArgs e)
        {

        }
        private void Adm_stud_new_AddrType_cmd_SelectedIndexChanged(object sender, EventArgs e)
        {
            //if (adm_stud_new_AddrType_cmd.SelectedIndex > 0)
            //{
            //    adm_stud_new_AddrType_cmd.StateCommon.ComboBox.Back.Color1 =
            //        PaletteManager.Instance.GlobalPalette.InputControlStyles.InputControlCommon.StateCommon.Back.Color1;
            //}
        }

        private void RequiredTextBox_TextChanged(object sender, EventArgs e)
        {
            var tb = sender as KryptonTextBox;
            if (tb != null)
            {
                tb.StateCommon.Back.Color1 = PaletteManager.Instance.GlobalPalette.InputControlStyles.InputControlCommon.StateCommon.Back.Color1;
                
            }
        }

        private void RequiredComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            var cb = sender as KryptonComboBox;
            if (cb != null)
            {
                cb.StateCommon.ComboBox.Back.Color1 = PaletteManager.Instance.GlobalPalette.InputControlStyles.InputControlCommon.StateCommon.Back.Color1;
            }
        }

        private bool ValidateRequiredFields()
        {
            bool allValid = true;

            // Required KryptonTextBox controls
            KryptonTextBox[] requiredTextBoxes = new KryptonTextBox[]
            {
                adm_stu_street_txt,
                Adm_stu_housenmb_txt,
                Adm_stu_addaddrCity_txt,
                Adm_stu_addaddrPostCode_txt
            };

            foreach (var tb in requiredTextBoxes)
            {
                if (string.IsNullOrWhiteSpace(tb.Text))
                {
                    tb.StateCommon.Back.Color1 = Color.Red;
                    allValid = false;
                }
                else
                {
                    tb.StateCommon.Back.Color1 = PaletteManager.Instance.GlobalPalette.InputControlStyles.InputControlCommon.StateCommon.Back.Color1;
                }
            }

            // County ComboBox
            if (Adm_stu_addaddrcountr_cmb.SelectedIndex <= 0)
            {
                Adm_stu_addaddrcountr_cmb.StateCommon.ComboBox.Back.Color1 = Color.Red;
                allValid = false;
            }
            else
            {
                Adm_stu_addaddrcountr_cmb.StateCommon.ComboBox.Back.Color1 =
                    PaletteManager.Instance.GlobalPalette.InputControlStyles.InputControlCommon.StateCommon.Back.Color1;
            }

            // Address Type ComboBox
            if (adm_stud_new_AddrType_cmd.SelectedIndex <= 0)
            {
                adm_stud_new_AddrType_cmd.StateCommon.ComboBox.Back.Color1 = Color.Red;
                allValid = false;
            }
            else
            {
                adm_stud_new_AddrType_cmd.StateCommon.ComboBox.Back.Color1 =
                    PaletteManager.Instance.GlobalPalette.InputControlStyles.InputControlCommon.StateCommon.Back.Color1;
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
            if (!EntryValidator.IsValidUKPostcode(Adm_stu_addaddrPostCode_txt.Text))
            {
                MessageBox.Show("Invalid UK postcode.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            AddressResult = new AddressDto
            {
                Street = adm_stu_street_txt.Text,
                HouseNo = Adm_stu_housenmb_txt.Text,
                County = Adm_stu_addaddrcountr_cmb.Text,
                City = Adm_stu_addaddrCity_txt.Text,
                PostCode = Adm_stu_addaddrPostCode_txt.Text,
                AddressType = adm_stud_new_AddrType_cmd.Text
            };

            this.DialogResult = DialogResult.OK;
            this.Close();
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

        private void adm_stu_addrAdd_validate_btn_Click(object sender, EventArgs e)
        {
            if (!ValidateRequiredFields())
            {
                MessageBox.Show("Please fill in all required fields.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                toolStripButton1.Enabled = false;
                return;
            }
            if (!EntryValidator.IsValidUKPostcode(Adm_stu_addaddrPostCode_txt.Text))
            {
                MessageBox.Show("Invalid UK postcode.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                toolStripButton1.Enabled = false;
                return;
            }
        }
    }
}
