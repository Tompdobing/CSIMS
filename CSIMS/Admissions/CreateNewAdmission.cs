using CSIMS.BusinessLogic.DataLayer;
using CSIMS.BusinessLogic.SettingsManager;
using CSIMS.BusinessLogic.Validator;
using CSIMS.Utilities;
using Krypton.Toolkit;
using System;
using System.Threading;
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
        private bool isFormLocked = false;
        private bool isMessageBoxShown = false; // Declare the isMessageBoxShown variable here
#pragma warning restore S1144 // Disables warning 1591

        #endregion
        public CreateNewAdmission()
        {
            InitializeComponent();
            FormLoad();
            // tabControl1.Hide();
            kryptonCommand1.Execute += kryptonCommand1_Execute;
        }

        private void CreateNewAdmission_Load(object sender, EventArgs e)
        {

        }

        private void FormLoad()
        {
            GlobalFormSetup.StaticFormSettings(this);
            GlobalFormSetup.DynamicFormSettings(this, "Admissions - Submit : Classification: Restricted : Area: Staff/Admin");
            localFormSetup.SetFormIcon(this);
            SetControlFormat();
            PaletteManager.Instance.ApplyPaletteToControls(this);
            //controlSetup.PopulateAdmissionsComboboxes(AdmiDetGenderCmb, AdmiDetReligion, AdmiDetResidStatcmb,AdmiDetCountyCmb, AdmiDetCountryCmb,AdmiDetParRelationshipcmd, AdmiDetParRelationshipcmd);
            adm_stu_details_tbc.Enabled = false;
            adm_stu_dob_dtp.CalendarTodayDate = DateTime.Now;
            adm_stu_RO_age_txt.ReadOnly = true;
            adm_stu_continue_btn.Enabled = false; // Initially disable the continue button
            WireValidationEvents();
            controlSetup.PopulateAdmissionsComboboxes(adm_stu_gender_cmb);
        }

        private void SetControlFormat()
        {
            adm_stu_dob_dtp.CalendarTodayDate = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Local);
            adm_stu_dob_dtp.MinDate = DateTime.SpecifyKind(new DateTime(2000, 1, 1, 0, 0, 0, DateTimeKind.Utc), DateTimeKind.Utc); // Fixed S6562 by specifying DateTimeKind
           
        }

        private void Adm_stu_continue_btn_Click(object sender, EventArgs e)
        {
            var result = KryptonMessageBox.Show(
                "Do you want to continue?",
                "Continue",
                KryptonMessageBoxButtons.YesNo,
                KryptonMessageBoxIcon.Question
            );

            adm_stu_details_tbc.Enabled = (result == DialogResult.Yes);
        }

        private void adm_stu_dob_dtp_Leave(object sender, EventArgs e)
        {
            CalculateAndSetAge(adm_stu_dob_dtp.Value, adm_stu_RO_age_txt);
        }

        // Call this in FormLoad() after InitializeComponent()
        private void WireValidationEvents()
        {
            adm_stu_forname_txt.TextChanged += ValidateRequiredFields;
            adm_stu_surname_txt.TextChanged += ValidateRequiredFields;
            adm_stu_gender_cmb.SelectedIndexChanged += ValidateRequiredFields;
            adm_stu_dob_dtp.ValueChanged += ValidateRequiredFields;
        }
        private void ValidateRequiredFields(object sender, EventArgs e)
        {
            bool forenameFilled = !string.IsNullOrWhiteSpace(adm_stu_forname_txt.Text);
            bool surnameFilled = !string.IsNullOrWhiteSpace(adm_stu_surname_txt.Text);
            bool genderSelected = adm_stu_gender_cmb.SelectedIndex > 0 ||
                                  (!string.IsNullOrWhiteSpace(adm_stu_gender_cmb.Text) && adm_stu_gender_cmb.SelectedIndex >= 0);
            bool dobSelected = adm_stu_dob_dtp.Value.Date != DateTime.MinValue.Date; // Fixed condition to avoid always evaluating to 'True'

            adm_stu_continue_btn.Enabled = forenameFilled && surnameFilled && genderSelected && dobSelected;
        }

        private void Adm_stu_addaddr_btn_Click(object sender, EventArgs e)
        {
            if (adm_stu_AddressDet_dgv.Columns.Count == 0)
            {
                adm_stu_AddressDet_dgv.Columns.Add("Street", "Street");
                adm_stu_AddressDet_dgv.Columns.Add("HouseNo", "House No");
                adm_stu_AddressDet_dgv.Columns.Add("County", "County");
                adm_stu_AddressDet_dgv.Columns.Add("City", "City");
                adm_stu_AddressDet_dgv.Columns.Add("PostCode", "Post Code");
                adm_stu_AddressDet_dgv.Columns.Add("AddressType", "Address Type");
            }

            using (var addNewAddress = new AddNewAddress())
            {
                if (addNewAddress.ShowDialog() == DialogResult.OK && addNewAddress.AddressResult != null)
                {
                    var addr = addNewAddress.AddressResult;
                    adm_stu_AddressDet_dgv.Rows.Add(
                        addr.Street,
                        addr.HouseNo,
                        addr.County,
                        addr.City,
                        addr.PostCode,
                        addr.AddressType
                    );
                }
            }
        }

        private void toolStripButton2_Click(object sender, EventArgs e)
        {

        }


        private void kryptonCommand1_Execute(object sender, EventArgs e)
        {
            adm_stu_AddressDet_dgv.Columns.Add("Forename", "Forename");
            adm_stu_AddressDet_dgv.Columns.Add("Surname", "Surname");
            adm_stu_AddressDet_dgv.Columns.Add("DateOfBirth", "Date of Birth");
            adm_stu_AddressDet_dgv.Columns.Add("Gender", "Gender");
            adm_stu_AddressDet_dgv.Columns.Add("AdmissionId", "Admission ID");
            Thread.Sleep(1000); // Simulate a delay for demonstration purposes
            // Add 3 rows of random data to adm_stu_AddressDet_dgv
            private static readonly Random random = new Random();
        string[] forenames = { "Alice", "Bob", "Charlie", "Diana", "Edward" };
            string[] surnames = { "Smith", "Johnson", "Williams", "Brown", "Jones" };
            string[] genders = { "Male", "Female", "Other" };

            for (int i = 0; i < 3; i++)
            {
                string forename = forenames[random.Next(forenames.Length)];
                string surname = surnames[random.Next(surnames.Length)];
                DateTime dob = DateTime.Now.AddYears(-random.Next(10, 20)).AddDays(random.Next(1, 365));
                string gender = genders[random.Next(genders.Length)];
                int admissionId = random.Next(10000, 99999);

                adm_stu_AddressDet_dgv.Rows.Add(forename, surname, dob.ToShortDateString(), gender, admissionId);
            }
        }
    }
}
