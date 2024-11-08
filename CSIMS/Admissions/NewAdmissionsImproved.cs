using CSIMS.BusinessLogic.DataLayer;
using CSIMS.BusinessLogic.SettingsManager;
using CSIMS.BusinessLogic.Validator;
using Krypton.Toolkit;
using System;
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
            Size = new System.Drawing.Size(1215, 936);
            SetControlFormat();
            // tabPage3.Enabled = false; // Disable the tab instead of locking it
            // tabPage4.Enabled = false; // Disable the tab instead of locking it
            controlSetup.PopulateAdmissionsComboboxes(AdmiDetGenderCmb, AdmiDetNatiocmb, AdmiDetParRelationshipcmd, AdmiDetBehaviourLevelcmb, AdmiDetTransportcmd,
                AdmiDetEthnicityCmb, AdmiDetPrimLangcmb, AdmiDetReligionCmb, AdmiDetCountyCmb, AdmiDetECRelationshipcmb, AdmiDetCountryCmb);
            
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


        private void GroupBox1_Enter(object sender, EventArgs e)
        {
            // Method intentionally left empty.
        }

        private void toolStripButton2_Click(object sender, EventArgs e)
        {
            Controls.Clear();
            InitializeComponent();
            FormLoad();
            //PopulateControlsRandomly(this);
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

            // Method to generate a random date before 2013
            DateTime GenerateRandomDate()
            {
                DateTime start = new DateTime(1900, 1, 1);
                DateTime end = new DateTime(2013, 1, 1);
                int range = (end - start).Days;
                return start.AddDays(random.Next(range));
            }

            // Recursive method to handle controls within containers
            void HandleControls(Control.ControlCollection controls)
            {
                foreach (Control control in controls)
                {
                    if (control is TextBox textBox)
                    {
                        if (control.Name == AdmiDetPostalCodetxt.Name)
                        {
                            textBox.Text = GenerateRandomString(6);
                        }
                        // Populate TextBox with a random string
                        textBox.Text = GenerateRandomString(10); // Example: 10 characters long
                    }
                    else if (control is KryptonComboBox comboBox)
                    {
                        // Select a random item from the ComboBox if it has items
                        if (comboBox.Items.Count > 0)
                        {
                            comboBox.SelectedIndex = random.Next(0, comboBox.Items.Count);
                        }
                    }
                    else if (control is KryptonCheckBox checkBox)
                    {
                        // Randomly check or leave the CheckBox unchecked
                        checkBox.Checked = random.Next(2) == 0;
                    }
                    else if (control is KryptonDateTimePicker dateTimePicker)
                    {
                        // Set a random date before 2013
                        dateTimePicker.Value = GenerateRandomDate();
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

        private void AdmiDetDobdtp_ValueChanged(object sender, EventArgs e)
        {
            // Method intentionally left empty.
        }

        private void AdmiDetAgetxt_TextChanged(object sender, EventArgs e)
        {
            // Method intentionally left empty.
        }

        private void kryptonLabel5_Click(object sender, EventArgs e)
        {
            // Method intentionally left empty.
        }

        private void AdmiDetGenderCmb_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Method intentionally left empty.
        }

        private void kryptonLabel9_Click(object sender, EventArgs e)
        {
            // Method intentionally left empty.
        }

        private void kryptonLabel4_Click(object sender, EventArgs e)
        {
            // Method intentionally left empty.
        }

        private void kryptonLabel15_Click(object sender, EventArgs e)
        {
            // Method intentionally left empty.
        }

        private void kryptonButton1_Click_1(object sender, EventArgs e)
        {
            //lock additional tabs on tab control until this button is pressed


        }

        private void groupBox1_Enter_1(object sender, EventArgs e)
        {
            // Method intentionally left empty.
        }


        private void toolStripButton1_Click(object sender, EventArgs e)
        {
            // Debug statement to check the value of Ethnicity



            if (string.IsNullOrEmpty(AdmiDetSurnametxt.Text) ||
                string.IsNullOrEmpty(AdmiDetFornametxt.Text) ||
                string.IsNullOrEmpty(AdmiDetParContactNumbertxt.Text) ||
                string.IsNullOrEmpty(AdmiDetFAddr1txt.Text) ||
                string.IsNullOrEmpty(AdmiDetPostalCodetxt.Text))
            {
                KryptonMessageBox.Show("You have not completed mandatory fields. Mandatory Fields are listed below \n\nLegal Surname\nLegal Forename\nTelephone\nAddress Line 1\nPostalCode", "CSIMSHQ - Error", KryptonMessageBoxButtons.OK, KryptonMessageBoxIcon.Error, KryptonMessageBoxDefaultButton.Button1);
                return;
            }
            if (!AdmissionsValidations.IsValidUKPostcode(AdmiDetPostalCodetxt.Text))
            {
                KryptonMessageBox.Show("CSIMSHQ Encountered an error \n\nThe post code you have provided does not match the required format", "CSIMSHQ - Error", KryptonMessageBoxButtons.OK, KryptonMessageBoxIcon.Error, KryptonMessageBoxDefaultButton.Button3);
                return;
            }
            var parameters = new StudentAdmissionParameters
            {
                AddressLine1 = AdmiDetFAddr1txt,
                AddressLine2 = AdmiDetFAddr2txt,
                AdmissionNotes = AdmiDetParNotestxt,
                AdoptionFlag = AdmiDetAdoptionFlagchk,
                BehaviourLevel = AdmiDetBehaviourLevelcmb,
                CanSchoolAdministerMeds = AdmiDetSchoolMedschk,
                CanWalkHome = AdmiDetWalkomeFlagchk,
                County = AdmiDetCountyCmb,
                CreatedBy = AdmiDetFornametxt,
                CustodyAgreement = AdmiDetECCusAgreechk,
                DangerousStudent = AdmiDeDangerouschk,
                DOB = AdmiDetDobdtp,
                EmergencyCanPickUp = AdmiDetECNPickupchk,
                EmergencyContactName = AdmiDetECNametxt,
                EmergencyEmailAddress = AdmiDetECEmailtxt,
                EmergencyRelationship = AdmiDetECRelationshipcmb,
                EmergencyTelephoneNumber = AdmiDetEChoneNumberxt,
                EmergencyWorkNumber = AdmiDetECWorknmbtxt,
                Ethnicity = AdmiDetEthnicityCmb,
                Forename = AdmiDetFornametxt,
                Gender = AdmiDetGenderCmb,
                Middlename = AdmiDetMidNmetxt,
                ModeOfTransport = AdmiDetTransportcmd,
                NameMediaAuth = AdmiDetSocialAuthchk,
                Nationality = AdmiDetNatiocmb,
                ParentContactNumber = AdmiDetParContactNumbertxt,
                ParentalResponsibility = AdmiDetParResponsibilitychk,
                ParentEmailAddress = AdmiDetParEmailAddresstxt,
                ParentForename = AdmiDetParForeNametxt,
                ParentsSeperated = AdmiDetParSepchk,
                ParentSurname = AdmiDetParSurNametxt,
                ParentMedicalConsent = AdmiDetECMedConcchk,
                PhotoLocation = "NEWLOCATION",
                PhotoMediaAuth = AdmiDetSocialAuthchk,
                PostalCode = AdmiDetPostalCodetxt,
                PreferredName = AdmiDetPrefNametxt,
                PreviousCustodyAgreement = AdmiDetECCusAgreechk,
                PrimaryLanguage = AdmiDetPrimLangcmb,
                Relationship = AdmiDetParRelationshipcmd,
                Religion = AdmiDetReligionCmb,
                SEN = AdmiDetSENchk,
                SeriousMedicalFlag = AdmiDetMedCondichk,
                SocialServiceFlag = AdmiDetSocialServicesFlagchk,
                Surname = AdmiDetSurnametxt,
                YPOnAntiDep = AdmiDetAntiDepchk
            };

            admissionData.SubmitStudentAdmission(parameters);

        }


        private void CalculateAndSetAge()
        {
            DateTime dob = AdmiDetDobdtp.Value;
            DateTime now = DateTime.Now;

            int years = now.Year - dob.Year;
            int months = now.Month - dob.Month;

            if (months < 0)
            {
                years--;
                months += 12;
            }

            AdmiDetAgetxt.Text = $"{years} Years {months} Months";
        }

        private void AdmiDetDobdtp_Leave(object sender, EventArgs e)
        {
            CalculateAndSetAge();

        }

        private void AdmiDetECMedContxt_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void toolStripButton3_Click(object sender, EventArgs e)
        {
            PopulateControlsRandomly(this);
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {
            // Method intentionally left empty.
        }

        private void AdmiDetSchoolMedschk_CheckStateChanged(object sender, EventArgs e)
        {
            if (AdmiDetSchoolMedschk.CheckState == CheckState.Checked)
            {
                KryptonMessageBox.Show("By checking this box, you authorize the school to administer medication to the student. Please note that the school will not be held responsible for any adverse effects or incorrect administration of medication.",
                    "Authorization Notice", KryptonMessageBoxButtons.OK, KryptonMessageBoxIcon.Warning, KryptonMessageBoxDefaultButton.Button3);
            }
        }
    }
}

