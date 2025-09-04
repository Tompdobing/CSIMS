using CSIMS.BusinessLogic.DataLayer;
using CSIMS.BusinessLogic.SettingsManager;
using CSIMS.BusinessLogic.Validator;
using CSIMS.Utilities;
using Krypton.Toolkit;
using System;
using System.Windows.Forms;

namespace CSIMS.Admissions
{
    public partial class CreateNewAdmission : BaseForm
    {
        #region Declarations
#pragma warning disable S1144 // Disables warning 1591
        private static readonly GlobalFormSetup GlobalFormSetup = new GlobalFormSetup();
        private static readonly localFormSetup localFormSetup = new localFormSetup();
        private static readonly ControlSetup controlSetup = new ControlSetup();
        private static readonly AdmissionsData admissionData = new AdmissionsData();
        private static readonly AdmissionsValidations admissionValidations = new AdmissionsValidations();
        private static readonly EntryValidator entryValidator = new EntryValidator();
        private static readonly Random random = new Random();

#pragma warning restore S1144 // Disables warning 1591
        #endregion

        public CreateNewAdmission()
        {
            InitializeComponent();
            FormLoad();
          
        }

        private void CreateNewAdmission_Load(object sender, EventArgs e)
        {
        }

        private void FormLoad()
        {
            GlobalFormSetup.StaticFormSettings(this);
            GlobalFormSetup.DynamicFormSettings(this, "Admissions - Submit : Classification: Restricted : Area: Staff/Admin");
            localFormSetup.SetFormIcon(this);
            //Size = new System.Drawing.Size(1540, 655);
            controlSetup.PopulateAdmissionsComboboxes(adm_stu_gender_cmb);
            SetControlFormat();
            PaletteManager.Instance.ApplyPaletteToControls(this);
            adm_stu_dob_dtp.CalendarTodayDate = DateTime.Now;
            adm_stu_RO_age_txt.ReadOnly = true;
            WireValidationEvents();
            adm_stu_details_tbc.Anchor = (AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right);
        }

        private void SetControlFormat()
        {
            var now = DateTime.Now;
            adm_stu_dob_dtp.CalendarTodayDate = DateTime.SpecifyKind(now, DateTimeKind.Local);
            adm_stu_dob_dtp.MinDate = DateTime.SpecifyKind(new DateTime(2000, 1, 1, 0, 0, 0, DateTimeKind.Utc), DateTimeKind.Utc);
        }

        private void Adm_stu_continue_btn_Click(object sender, EventArgs e)
        {
            // This method is intentionally left empty.
            // Implementation will be added when the continue button functionality is defined.
        }
        

        private void adm_stu_dob_dtp_Leave(object sender, EventArgs e)
        {
            CalculateAndSetAge(adm_stu_dob_dtp.Value, adm_stu_RO_age_txt);
        }

        private void WireValidationEvents()
        {
            adm_stu_forname_txt.TextChanged += ValidateRequiredFields;
            adm_stu_surname_txt.TextChanged += ValidateRequiredFields;
            adm_stu_gender_cmb.SelectedIndexChanged += ValidateRequiredFields;
            adm_stu_dob_dtp.ValueChanged += ValidateRequiredFields;
        }

        private void ValidateRequiredFields(object sender, EventArgs e)
        {
            //bool forenameFilled = !string.IsNullOrWhiteSpace(adm_stu_forname_txt.Text);
            //bool surnameFilled = !string.IsNullOrWhiteSpace(adm_stu_surname_txt.Text);
            //bool genderSelected = adm_stu_gender_cmb.SelectedIndex > 0 ||
            //                      (!string.IsNullOrWhiteSpace(adm_stu_gender_cmb.Text) && adm_stu_gender_cmb.SelectedIndex >= 0);
            //bool dobSelected = adm_stu_dob_dtp.Value.Date != DateTime.MinValue.Date;


        }

        private void Adm_stu_addaddr_btn_Click(object sender, EventArgs e)
        {

        }

        private void toolStripButton2_Click(object sender, EventArgs e)
        {
        }



        private void toolStripButton1_Click(object sender, EventArgs e)
        {
            bool postcodereg = EntryValidator.IsValidUKPostcode(Adm_stu_addaddrPostCode_txt.Text);
            if (!postcodereg)
            {
                KryptonMessageBox.Show("The postcode you have entered is not valid. Please check and try again.", "CSIMSHQ - Error", KryptonMessageBoxButtons.OK, KryptonMessageBoxIcon.Error, KryptonMessageBoxDefaultButton.Button1);
                return;
            }
        }

        private void Adm_stu_addaddrPostCode_txt_TextChanged(object sender, EventArgs e)
        {

        }

        private void kryptonLabel23_Click(object sender, EventArgs e)
        {

        }




        private void adm_stu_details_tbc_Click(object sender, EventArgs e)
        {

        }

        private void groupBox2_Enter(object sender, EventArgs e)
        {

        }
    }
}