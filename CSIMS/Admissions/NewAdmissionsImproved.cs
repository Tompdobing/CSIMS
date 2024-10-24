using CSIMS.BusinessLogic.DataLayer;
using CSIMS.BusinessLogic.SettingsManager;
using CSIMS.BusinessLogic.Validator;
using Krypton.Toolkit;
using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace CSIMS.Admissions
{
    public partial class NewAdmissionsImproved : KryptonForm
    {
        #region Declarations

        private static readonly GlobalFormSetup GlobalFormSetup = new GlobalFormSetup();
        private static readonly localFormSetup localFormSetup = new localFormSetup();
        private static readonly ControlSetup controlSetup = new ControlSetup();
        private static readonly AdmissionsData admissionData = new AdmissionsData();
        private static readonly AdmissionsValidations admissionValidations = new AdmissionsValidations();
        private static readonly EntryValidator entryValidator = new EntryValidator();

        private bool isFormLocked = false;
        private bool isMessageBoxShown = false; // Declare the isMessageBoxShown variable here
        #endregion
        public NewAdmissionsImproved()
        {
            InitializeComponent();
            

        }

        private void NewAdmissionsImproved_Load(object sender, EventArgs e)
        {
            FormLoad();
        }

        private void FormLoad()
        {
            GlobalFormSetup.StaticFormSettings(this);
            GlobalFormSetup.DynamicFormSettings(this, "Admissions - Submit : Classification: Restricted : Area: Staff/Admin");
            localFormSetup.SetFormIcon(this);
            SetControlFormat();
            

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {
            // Method intentionally left empty.
        }

        private void SetControlFormat()
        {
            AdmiDetAgetxt.ReadOnly = true;
        }

        
       


        private void Admdateofbirth_ValueChanged(object sender, EventArgs e)
        {
            // Method intentionally left empty.
        }

        private void kryptonButton1_Click(object sender, EventArgs e)
        {
            // Method intentionally left empty.
        }


        private void groupBox1_Enter(object sender, EventArgs e)
        {
            // Method intentionally left empty.
        }

        private void toolStripButton2_Click(object sender, EventArgs e)
        {
            //Controls.Clear();
            InitializeComponent();
            //FormLoad();
            PopulateControlsRandomly(this);
        }

        private void kryptonLabel6_Click(object sender, EventArgs e)
        {
            // Method intentionally left empty.
        }

        private void kryptonTextBox1_TextChanged(object sender, EventArgs e)
        {
            // Method intentionally left empty.
        }

        private void admissDOB_Validating(object sender, System.ComponentModel.CancelEventArgs e)
        {
            // Method intentionally left empty.
        }

        private void ResetForm()
        {
            // Method intentionally left empty.
        }

        private void kryptonScrollBar1_Scroll(object sender, ScrollEventArgs e)
        {
            // Method intentionally left empty.
        }



        private void postcode_txt_Leave(object sender, EventArgs e)
        {
            // Method intentionally left empty.
        }

       


        private void panel1_Click(object sender, EventArgs e)
        {
            if (panel1.Enabled == false)
            {
                MessageBox.Show("locked");
            }
        }

        private void NewAdmissionsImproved_Click(object sender, EventArgs e)
        {
            if (isFormLocked)
            {
                KryptonMessageBox.Show("An exception occurred during the form setup and has locked the form. \n\nClose and Reopen this form to try again.", "CSIMSHQ - Locked Form", KryptonMessageBoxButtons.OK, KryptonMessageBoxIcon.Error, KryptonMessageBoxDefaultButton.Button1);

            }
        }

      
        private void PopulateControlsRandomly(Form form)
        {
            Random random = new Random();

            // Method to generate a random string
            string GenerateRandomString(int length)
            {
                const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
                return new string(Enumerable.Repeat(chars, length)
                  .Select(s => s[random.Next(s.Length)]).ToArray());
            }

            // Recursive method to handle controls within containers
            void HandleControls(Control.ControlCollection controls)
            {
                foreach (Control control in controls)
                {
                    if (control is TextBox textBox)
                    {
                        // Populate TextBox with a random string
                        textBox.Text = GenerateRandomString(10); // Example: 10 characters long
                    }
                    else if (control is ComboBox comboBox)
                    {
                        // Select a random item from the ComboBox
                        if (comboBox.Items.Count > 0)
                        {
                            comboBox.SelectedIndex = random.Next(0, comboBox.Items.Count);
                        }
                    }
                    else if (control is CheckBox checkBox)
                    {
                        // Check the CheckBox
                        checkBox.Checked = true;
                    }
                    else if (control.HasChildren)
                    {
                        // If the control has children, recursively handle them
                        HandleControls(control.Controls);
                    }
                }
            }

            HandleControls(form.Controls);
        }


    }
}
