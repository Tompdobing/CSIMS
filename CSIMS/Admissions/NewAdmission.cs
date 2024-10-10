using CSIMS.BusinessLogic.DataLayer;
using CSIMS.BusinessLogic.SettingsManager;
using Krypton.Toolkit;
using System;
using System.ComponentModel;
using System.Windows.Forms;
using Label = System.Windows.Forms.Label;
using TextBox = System.Windows.Forms.TextBox;


namespace CSIMS.Admissions
{
    public partial class NewAdmission : KryptonForm
    {
        #region Declarations
        private static readonly GlobalFormSetup GlobalFormSetup = new GlobalFormSetup();
        private static readonly localFormSetup localFormSetup = new localFormSetup();
        private static readonly ControlSetup controlSetup = new ControlSetup();
        private static readonly AdmissionsData admissionData = new AdmissionsData();
        private static readonly AdmissionsValidations admissionValidations = new AdmissionsValidations();
        #endregion

        public NewAdmission()
        {
            InitializeComponent();
            FormSetup();

        }


        private void NewAdmission_Load(object sender, EventArgs e)
        {
            // Method intentionally left empty.
        }

        private void FormSetup()
        {
            GlobalFormSetup.StaticFormSettings(this);
            GlobalFormSetup.DynamicFormSettings(this, "New Admission : Classification: Restricted");
            localFormSetup.SetFormIcon(this);
            StudentAdmissionTextlbl.Text = controlSetup.getControlValue(StudentAdmissionTextlbl.Name);
            admidob.Format = DateTimePickerFormat.Custom;
            admidob.CustomFormat = "dd/MM/yyyy";
            admidob.Value = DateTime.Now;
            //controlSetup.PopulateGenderCombobox(admisgendercmb, this);
            controlSetup.PopulateDeviceType(admisdevicecmb);
            admidob.Validating += admidob_Validating;
            admisLableremaining.Text = "Remaining Characters:\n" + "500";
        }

        private void admidob_ValueChanged(object sender, EventArgs e)
        {

            CalculateAndSetAge(admidob, agelbl);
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


        private void kryptonButton1_Click(object sender, EventArgs e)
        {
            // Method intentionally left empty.
        }

        private void admidob_Validating(object sender, CancelEventArgs e)
        {
            DateTime temp;
            if (!DateTime.TryParse(admidob.Text, out temp))
            {
                MessageBox.Show("Invalid date format. Please enter a valid date.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                e.Cancel = true;
            }
        }

        private void TextBox_Enter(object sender, EventArgs e)
        {
            TextBox textBox = sender as TextBox;
            if (textBox != null)
            {
                textBox.SelectAll();
            }
        }

        private void surnametxt_Enter(object sender, EventArgs e)
        {
            surnametxt.SelectAll();

        }

        private void admisfornametxt_Enter(object sender, EventArgs e)
        {
            admisfornametxt.SelectAll();
        }

        private void admislocationtxt_Enter(object sender, EventArgs e)
        {
            admislocationtxt.SelectAll();
        }


        private void admisTelephonetxt_Enter(object sender, EventArgs e)
        {
            admisTelephonetxt.SelectAll();
        }

        private void admisaddrl1_Enter(object sender, EventArgs e)
        {
            admisaddrl1.SelectAll();
        }

        private void admisaddrl2_Enter(object sender, EventArgs e)
        {
            admisaddrl2.SelectAll();
        }

        private void admiscountytxt_Enter(object sender, EventArgs e)
        {
            admiscountytxt.SelectAll();
        }

        private void admispostaltxt_Enter(object sender, EventArgs e)
        {
            admispostaltxt.SelectAll();




        }

        private void kryptonButton2_Click(object sender, EventArgs e)
        {
            // Method intentionally left empty.
        }

        private void ResetForm()
        {
            surnametxt.Text = "";
            admisfornametxt.Text = "";
            admisgendercmb.SelectedIndex = -1;
            admisdevicecmb.SelectedIndex = -1;
            admislocationtxt.Text = "";

            admisTelephonetxt.Text = "";
            kryptonCheckBox1.CheckState = CheckState.Unchecked;
            admisaddrl1.Text = "";
            admisaddrl2.Text = "";
            admiscountytxt.Text = "";
            admispostaltxt.Text = "";
            admisnotes.Text = "";
        }

        private void admisnotes_TextChanged(object sender, EventArgs e)
        {
            int RemainingCharacters = 500 - admisnotes.Text.Length;
            admisLableremaining.Text = "Remaining Characters: \n" + RemainingCharacters.ToString();
        }

        private void basicdetailsgpbx_Enter(object sender, EventArgs e)
        {
            // Method intentionally left empty.
        }

        private void toolStripButton1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(surnametxt.Text) || string.IsNullOrEmpty(admisfornametxt.Text) || string.IsNullOrEmpty(admisTelephonetxt.Text) || string.IsNullOrEmpty(admisaddrl1.Text) || string.IsNullOrEmpty(admispostaltxt.Text))
            {
                KryptonMessageBox.Show("You have not completed mandatory fields. Mandatory Fields are listed below \n\nLegal Surname\nLegal Forename\nTelephone\nAddress Line 1\nPostalCode", "CSIMSHQ - Error", KryptonMessageBoxButtons.OK, KryptonMessageBoxIcon.Error, KryptonMessageBoxDefaultButton.Button1);
                return;
            }
            if (AdmissionsValidations.IsValidUKPostcode(admispostaltxt.Text) == false)
            {
                KryptonMessageBox.Show("CSIMSHQ Encountered an error \n\nThe post code you have provided does not match the required format", "CSIMSHQ - Error", KryptonMessageBoxButtons.OK, KryptonMessageBoxIcon.Error, KryptonMessageBoxDefaultButton.Button3);
                return;
            }
            if (admissionValidations.CheckForDuplicateSubmissions(admisfornametxt, surnametxt) == true)
            {
                //admissionData.SubmitStudentAdmission(surnametxt, admisfornametxt, admisgendercmb, admidob, admisdevicecmb, admislocationtxt,
                 //                                    admisTelephonetxt, kryptonCheckBox1, admisaddrl1, admisaddrl2, admiscountytxt,
                 //                                    admispostaltxt, admisnotes);
            }

        }

        private void toolStripButton2_Click(object sender, EventArgs e)
        {
            ResetForm();
        }
    }
}
// Path: CSIMS/Admissions/AdmissionSearch.cs
