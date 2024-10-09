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
            AdmiParSameAdd_ckkbox.CheckedChanged += AdmiParSameAdd_ckkbox_CheckedChanged;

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
            controlSetup.PopulateGenderCombobox(AdminStuGen_cmb, this, () =>
            {
                isFormLocked = true;
                this.Click += NewAdmissionsImproved_Click;
            });

            controlSetup.PopulateAdmissionsComboboxes(AdmisStuNati_cmb, AdmisParRel_CMB, AdmiStudBeh_cmb, AdmiStudEthni_cmb, AdminStuTransport_cmb, admistuMotherT_cmb);
            AdmisDOB_dtp.Format = DateTimePickerFormat.Custom;
            AdmisDOB_dtp.CustomFormat = "dd/MM/yyyy";
            AdmisDOB_dtp.Value = DateTime.Now;
            AdmisDOB_dtp.Validating += admissDOB_Validating;
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {
            // Method intentionally left empty.
        }

        private void SetControlFormat()
        {
            foreach (Label item in groupBox1.Controls.OfType<Label>())
            {
                item.Font = new Font("Trebuchet MS", 10, FontStyle.Bold);
            }
        }

        private void CalculateAndSetAge(KryptonDateTimePicker datePicker, Label ageLabel)
        {
            DateTime birthDate = datePicker.Value;
            DateTime today = DateTime.Today;

            int years = today.Year - birthDate.Year;
            int months = today.Month - birthDate.Month;
            int days = today.Day - birthDate.Day;

            if (days < 0)
            {
                months--;
                days += DateTime.DaysInMonth(today.Year, today.Month);
            }

            if (months < 0)
            {
                years--;
                months += 12;
            }

            ageLabel.Text = $"{years} Years {months} Months";
        }

        private bool CheckStudentAgeForSchool(KryptonDateTimePicker datePicker)
        {
            DateTime birthDate = datePicker.Value;
            // Define the date ranges for school start
            DateTime startRange2011 = new DateTime(2011, 9, 1);
            DateTime endRange2011 = new DateTime(2012, 8, 31);
            DateTime startRange2012 = new DateTime(2012, 9, 1);
            DateTime endRange2012 = new DateTime(2013, 8, 31);

            // Check if the birthdate falls within the 2011-2012 range
            if (birthDate >= startRange2011 && birthDate <= endRange2011)
            {
                //KryptonMessageBox.Show("The student is of the correct age for starting school in the 2011-2012 academic year.", "Age Verification", KryptonMessageBoxButtons.OK, KryptonMessageBoxIcon.Information, KryptonMessageBoxDefaultButton.Button1);
                KryptonMessageBox.Show("The student is of the correct age for starting school in the 2011-2012 academic year.", "Age Verification", KryptonMessageBoxButtons.OK, KryptonMessageBoxIcon.Information);

                toolStripButton1.Enabled = true;
                AdminStuAge_lbl.ForeColor = Color.DarkGreen;
                return true;
            }
            // Check if the birthdate falls within the 2012-2013 range
            else if (birthDate >= startRange2012 && birthDate <= endRange2012)
            {
                KryptonMessageBox.Show("The student is of the correct age for starting school in the 2012-2013 academic year.", "Age Verification", KryptonMessageBoxButtons.OK, KryptonMessageBoxIcon.Error);
                return false;
            }
            else
            {
                KryptonMessageBox.Show("The student does not fall within the correct age range for starting school in the specified academic years.", "Age Verification", KryptonMessageBoxButtons.OK, KryptonMessageBoxIcon.Error);
                toolStripButton1.Enabled = true;
                AdminStuAge_lbl.ForeColor = Color.Black;
                return false;
            }
        }


        private void admdateofbirth_ValueChanged(object sender, EventArgs e)
        {
            CalculateAndSetAge(AdmisDOB_dtp, AdminStuAge_lbl);

        }

        private void kryptonButton1_Click(object sender, EventArgs e)
        {
            // Method intentionally left empty.
        }

        private void admissDOB_ValueChanged(object sender, EventArgs e)
        {
            CalculateAndSetAge(AdmisDOB_dtp, AdminStuAge_lbl);
            //CheckStudentAgeForSchool(AdmisDOB_dtp);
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
            //int RemainingCharacters = 500 - kryptonTextBox1.Text.Length;
            //charlbl.Text = "Remaining Characters: \n" + RemainingCharacters.ToString();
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

        private void toolStripButton1_Click(object sender, EventArgs e)
        {
            if (!AdmissionsValidations.IsValidUKPostcode(AdmiStuAPostcode_txt.Text))
            {
                return;
            }
            if (CheckStudentAgeForSchool(AdmisDOB_dtp) == false)
            {
                return;
            }

                admissionData.SubmitStudentAdmission(AdmisStuForeName_txt, AdmisStuSur_txt, AdminStuGen_cmb, AdmisDOB_dtp, AdmisStuNati_cmb, AdmiStuAddr1_txt, AdmiStuAddr2_txt, AdmiStuCounty_txt, AdmiStuAPostcode_txt, AdmisParName_txt
            , AdmisParRel_CMB, AdmiParPR_ckbox, AdminParCntNum_TXT, AdminParMob_txt, AdminParWorkNum_txt, AdmiParAddr1_txt, AdmiParAddr2_txt, AdmiParCounty_txt, AdmiParPostCode_txt, AdmiStuPreSch_txt, AdmiStuPOC_txt, AdmiStuSchConNum_txt
            , AdmiStudBeh_cmb, AdmiStudEthni_cmb, AdmiStuL, AdmiStudEthni_cmb, AdminStuTransport_cmb, AdmiStuWalkHomeFlag_cmb, AdmiStuSocialSF, admistuChildNPlan, admistuParSep, AdmisStudNotes_txt,
            admistuMotherT_cmb);



        }

        private void postcode_txt_Leave(object sender, EventArgs e)
        {
            // Method intentionally left empty.
        }

        private void AdmiParSameAdd_ckkbox_CheckedChanged(object sender, EventArgs e)
        {
            //AdmiParSameAdd_ckkbox.CheckedChanged += new EventHandler(AdmiParSameAdd_ckkbox_CheckedChanged);
            // Check if the checkbox is checked
            if (AdmiParSameAdd_ckkbox.Checked)
            {
                // Copy values from student address to parent address textboxes
                AdmiParAddr1_txt.Text = AdmiStuAddr1_txt.Text;
                AdmiParAddr2_txt.Text = AdmiStuAddr2_txt.Text;
                AdmiParCounty_txt.Text = AdmiStuCounty_txt.Text;
                AdmiParPostCode_txt.Text = AdmiStuAPostcode_txt.Text;

                // Lock the parent address textboxes for editing
                AdmiParAddr1_txt.ReadOnly = true;
                AdmiParAddr2_txt.ReadOnly = true;
                AdmiParCounty_txt.ReadOnly = true;
                AdmiParPostCode_txt.ReadOnly = true;
            }
            else
            {
                // Unlock the parent address textboxes for editing if the checkbox is unchecked
                AdmiParAddr1_txt.ReadOnly = false;
                AdmiParAddr2_txt.ReadOnly = false;
                AdmiParCounty_txt.ReadOnly = false;
                AdmiParPostCode_txt.ReadOnly = false;
            }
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

        private void AdmisDOB_dtp_Leave(object sender, EventArgs e)
        {

            CheckStudentAgeForSchool(AdmisDOB_dtp);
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
