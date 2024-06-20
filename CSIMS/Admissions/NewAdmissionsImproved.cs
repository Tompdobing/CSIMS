using CSIMS.BusinessLogic.DataLayer;
using CSIMS.BusinessLogic.SettingsManager;
using Krypton.Toolkit;
using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using CSIMS.BusinessLogic.Validator;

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
            GlobalFormSetup.DynamicFormSettings(this, "Update Admission Details : Classification: Restricted : Area: Staff/Admin");
            localFormSetup.SetFormIcon(this);
            controlSetup.PopulateGenderCombobox(admisgendercmb);
            admissDOB.Format = DateTimePickerFormat.Custom;
            admissDOB.CustomFormat = "dd/MM/yyyy";
            admissDOB.Value = DateTime.Now;
            admissDOB.Validating += admissDOB_Validating;
            // SetControlFormas();
            // StudentAdmissionTextlbl.Text = controlSetup.getControlValue(StudentAdmissionTextlbl.Name);
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void SetControlFormas()
        {
            foreach (Label item in groupBox1.Controls.OfType<Label>())
            {
                item.Font = new Font("Trebuchet MS", 10, FontStyle.Bold);
            }
        }
        private void CalculateAndSetAge(KryptonDateTimePicker datePicker, KryptonLabel ageLabel)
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

        private void admdateofbirth_ValueChanged(object sender, EventArgs e)
        {
            CalculateAndSetAge(admissDOB, kryptonLabel4);
        }

        private void kryptonButton1_Click(object sender, EventArgs e)
        {

        }

        private void admissDOB_ValueChanged(object sender, EventArgs e)
        {
            CalculateAndSetAge(admissDOB, kryptonLabel4);
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void toolStripButton2_Click(object sender, EventArgs e)
        {
         
                ResetForm();
           
        }

        private void kryptonLabel6_Click(object sender, EventArgs e)
        {

        }

        private void kryptonTextBox1_TextChanged(object sender, EventArgs e)
        {
            //int RemainingCharacters = 500 - kryptonTextBox1.Text.Length;
            //charlbl.Text = "Remaining Characters: \n" + RemainingCharacters.ToString();
        }

        private void admissDOB_Validating(object sender, System.ComponentModel.CancelEventArgs e)
        {

        }

        private void ResetForm()
        {
            // Reset all TextBoxes
            foreach (var control in this.Controls)
            {
                if (control is KryptonTextBox)
                {
                    ((KryptonTextBox)control).Text = string.Empty;
                }
            }

            // Reset DateTimePicker
            admissDOB.Value = DateTime.Now;
            //kryptonCheckBox1.CheckState = CheckState.Unchecked;
            admisgendercmb.SelectedIndex = -1;
            //conttypecmb.SelectedIndex = -1;

        }

        private void kryptonScrollBar1_Scroll(object sender, ScrollEventArgs e)
        {

        }

        private void toolStripButton1_Click(object sender, EventArgs e)
        {

        }

        private void postcode_txt_Leave(object sender, EventArgs e)
        {
            if (entryValidator.IsValidUKPostcode(postcode_txt.Text))
            {
                MessageBox.Show("Match");
            }
            else
            {
                MessageBox.Show("no Mathc");
            }
            
        }
    }
}

