using CSIMS.BusinessLogic.DataLayer;
using CSIMS.BusinessLogic.SettingsManager;
using CSIMS.BusinessLogic.Validator;
using CSIMS.Utilities;
using Krypton.Toolkit;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace CSIMS.Admissions
{
    /// <summary>
    /// Form for adding a new address in the admissions module.
    /// Provides validation for required fields and UK postcode format.
    /// </summary>
    public partial class AddNewAddress : BaseForm
    {
        #region Declarations
        private static readonly GlobalFormSetup GlobalFormSetup = new GlobalFormSetup();
        private static readonly localFormSetup localFormSetup = new localFormSetup();
        private readonly ControlSetup controlSetup = new ControlSetup(); // Added instance of ControlSetup
        private static readonly EntryValidator entryValidator = new EntryValidator(); // Added instance of EntryValidator
        
        /// <summary>
        /// Gets the address data transfer object containing the entered address information.
        /// This property is populated when the form is successfully validated and submitted.
        /// </summary>
        public AddressDto AddressResult { get; private set; }
        #endregion

        /// <summary>
        /// Initializes a new instance of the AddNewAddress form.
        /// Sets up the form with default settings and loads initial configuration.
        /// </summary>
        public AddNewAddress()
        {
            InitializeComponent();

            // DoubleBuffered and Paint event now handled by BaseForm.
            // Remove any Paint event subscription here.
            FormLoad();
        }

        /// <summary>
        /// Configures the form settings, sets up event handlers, and populates combo boxes.
        /// This method is called during form initialization.
        /// </summary>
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

        /// <summary>
        /// Handles the Load event of the AddNewAddress form.
        /// Currently not implemented.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The event data.</param>
        private void AddNewAddress_Load(object sender, EventArgs e)
        {

        }

        /// <summary>
        /// Handles the SelectedIndexChanged event for the address type combo box.
        /// Currently not implemented.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The event data.</param>
        private void Adm_stud_new_AddrType_cmd_SelectedIndexChanged(object sender, EventArgs e)
        {
           
        }

        /// <summary>
        /// Handles the TextChanged event for required text boxes.
        /// Resets the background color to the default palette color when the user types.
        /// </summary>
        /// <param name="sender">The source of the event (KryptonTextBox).</param>
        /// <param name="e">The event data.</param>
        private void RequiredTextBox_TextChanged(object sender, EventArgs e)
        {
            var tb = sender as KryptonTextBox;
            if (tb != null)
            {
                tb.StateCommon.Back.Color1 = PaletteManager.Instance.GlobalPalette.InputControlStyles.InputControlCommon.StateCommon.Back.Color1;

            }
        }

        /// <summary>
        /// Handles the SelectedIndexChanged event for required combo boxes.
        /// Resets the background color to the default palette color when the user makes a selection.
        /// </summary>
        /// <param name="sender">The source of the event (KryptonComboBox).</param>
        /// <param name="e">The event data.</param>
        private void RequiredComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            var cb = sender as KryptonComboBox;
            if (cb != null)
            {
                cb.StateCommon.ComboBox.Back.Color1 = PaletteManager.Instance.GlobalPalette.InputControlStyles.InputControlCommon.StateCommon.Back.Color1;
            }
        }

        /// <summary>
        /// Validates all required fields on the form.
        /// Highlights invalid fields with a red background color.
        /// </summary>
        /// <returns>True if all required fields are valid; otherwise, false.</returns>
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

        /// <summary>
        /// Handles the Click event for the submit button (toolStripButton1).
        /// Validates the form, checks UK postcode format, and creates an AddressDto if validation passes.
        /// Closes the form with DialogResult.OK on success.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The event data.</param>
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

            DialogResult = DialogResult.OK;
            Close();
        }

        /// <summary>
        /// Resets the form by clearing all controls and reinitializing the form.
        /// This method recreates the form from scratch.
        /// </summary>
        private void ResetControl()
        {

            Controls.Clear();
            InitializeComponent();
            FormLoad();
        }

        /// <summary>
        /// Handles the Click event for the reset button (toolStripButton2).
        /// Calls the ResetControl method to clear the form.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The event data.</param>
        private void toolStripButton2_Click(object sender, EventArgs e)
        {
            ResetControl();
        }

        /// <summary>
        /// Handles the TextChanged event for the city text box.
        /// Currently not implemented.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The event data.</param>
        private void AdmiDetCitytxt_TextChanged(object sender, EventArgs e)
        {

        }

        /// <summary>
        /// Handles the Paint event for the Krypton panel.
        /// Currently not implemented. 
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The paint event data.</param>
        private void kryptonPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        /// <summary>
        /// Handles the Click event for the validate button.
        /// Performs form validation and displays error messages if validation fails.
        /// Does not submit the form, only validates the current input.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The event data.</param>
        private void adm_stu_addrAdd_validate_btn_Click(object sender, EventArgs e)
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

        }

        /// <summary>
        /// Handles the Click event for the clear button.
        /// Resets the form to its initial state by calling ResetControl.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The event data.</param>
        private void Adm_stu_addrAdd_clear_btn_Click(object sender, EventArgs e)
        {
            ResetControl();
            //KryptonMessageBox.Show("This feature is currently under development.", "Under Development", KryptonMessageBoxButtons.OK, KryptonMessageBoxIcon.Information);
        }
    }
}
