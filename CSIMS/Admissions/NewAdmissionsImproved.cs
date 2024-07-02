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
        private static readonly StudentAdmissionsConstructor studentAdmissionsConstructor = new StudentAdmissionsConstructor();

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
            GlobalFormSetup.DynamicFormSettings(this, "Update Admission Details : Classification: Restricted : Area: Staff/Admin");
            localFormSetup.SetFormIcon(this);
            controlSetup.PopulateGenderCombobox(AdminStuGen_cmb);
            controlSetup.PopulateAdmissionsComboboxes(AdmisStuNati_cmb, AdmisParRel_CMB, AdmiStudBeh_cmb, AdmiStudEthni_cmb, AdminStuTransport_cmb);
            AdmisDOB_dtp.Format = DateTimePickerFormat.Custom;
            AdmisDOB_dtp.CustomFormat = "dd/MM/yyyy";
            AdmisDOB_dtp.Value = DateTime.Now;
            AdmisDOB_dtp.Validating += admissDOB_Validating;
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
            CalculateAndSetAge(AdmisDOB_dtp, kryptonLabel4);
        }

        private void kryptonButton1_Click(object sender, EventArgs e)
        {

        }

        private void admissDOB_ValueChanged(object sender, EventArgs e)
        {
            CalculateAndSetAge(AdmisDOB_dtp, kryptonLabel4);
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void toolStripButton2_Click(object sender, EventArgs e)
        {
            Controls.Clear();
            InitializeComponent();
            FormLoad();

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


        }

        private void kryptonScrollBar1_Scroll(object sender, ScrollEventArgs e)
        {

        }

        private void toolStripButton1_Click(object sender, EventArgs e)
        {

            if (!admissionValidations.IsValidUKPostcode(AdmiStuAPostcode_txt.Text))
            {
                

            }
           





        }

        private void postcode_txt_Leave(object sender, EventArgs e)
        {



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

        private StudentAdmissionsConstructor GatherAdmissionDetails()
        {
            StudentAdmissionsConstructor admissionDetails = new StudentAdmissionsConstructor
            {
                Forename = AdmisStuForeName_txt, // Assuming txtForename is a KryptonTextBox on your form
                Surname = AdmisStuSur_txt, // Assuming txtSurname is a KryptonTextBox on your form
                Gender = AdminStuGen_cmb, // Assuming cmbGender is a KryptonComboBox on your form
                DOB = AdmisDOB_dtp, // Assuming dtpDOB is a KryptonDateTimePicker on your form
                Nationality = AdmisStuNati_cmb,
                AddressLine1 = AdmiStuAddr1_txt,
                AddressLine2 = AdmiStuAddr2_txt,
                County = AdmiStuCounty_txt,
                Postcode = AdmiStuAPostcode_txt,
                ParentName = AdmisParName_txt,
                ParentRelationship = AdmisParRel_CMB,
                ParContactNumber = AdminParCntNum_TXT,
                ParMobileNumber = AdminParMob_txt,
                ParWorkNumber = AdminParWorkNum_txt,
                ParAddrLine1 = AdmiParAddr1_txt,
                ParAddrLine2 = AdmiParAddr2_txt,
                ParCounty = AdmiParCounty_txt,
                ParPostcode = AdmiParPostCode_txt,
                PreviousSchool = AdmiStuPreSch_txt,
                PointofContact = AdmiStuPOC_txt,
                ContactNumber = AdmiStuSchConNum_txt,
                BehaviourLevel = AdmiStudBeh_cmb,
                Ethnicity = AdmiStudEthni_cmb,
                Transport = AdminStuTransport_cmb
                // Populate other properties similarly...
            };

            return admissionDetails;
        }




    }
}

