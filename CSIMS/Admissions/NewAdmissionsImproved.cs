using CSIMS.BusinessLogic.DataLayer;
using CSIMS.BusinessLogic.SettingsManager;
using CSIMS.BusinessLogic.Validator;
using CSIMS.Utilities;
using Krypton.Toolkit;
using Krypton.Toolkit.Suite.Extended.AdvancedDataGridView;
using Krypton.Toolkit.Suite.Extended.Core;
using Krypton.Toolkit.Suite.Extended.Data.Visualisation.ScottPlot;
using Krypton.Toolkit.Suite.Extended.Dialogs;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows.Controls.Primitives;
using System.Windows.Forms;

namespace CSIMS.Admissions
{
    public partial class NewAdmissionsImproved : BaseForm
    {
        #region Declarations

        private static readonly GlobalFormSetup GlobalFormSetup = new GlobalFormSetup();
        private static readonly localFormSetup localFormSetup = new localFormSetup();
        private static readonly ControlSetup controlSetup = new ControlSetup();
        private static readonly AdmissionsData admissionData = new AdmissionsData();
        #pragma warning disable S1144 // Disables warning 1591
        private static readonly AdmissionsValidations admissionValidations = new AdmissionsValidations();
        private static readonly EntryValidator entryValidator = new EntryValidator();
        private bool isFormLocked = false;
        private bool isMessageBoxShown = false; // Declare the isMessageBoxShown variable here
        #pragma warning restore S1144 // Disables warning 1591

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
            PaletteManager.Instance.ApplyPaletteToControls(this);
            //controlSetup.PopulateAdmissionsComboboxes(AdmiDetGenderCmb, AdmiDetReligion, AdmiDetResidStatcmb,AdmiDetCountyCmb, AdmiDetCountryCmb,AdmiDetParRelationshipcmd, AdmiDetParRelationshipcmd);
            //AdmiDetPostalCodetxt.MaxLength = 8;
            //AdmiBasNotesDGV.Columns.Add("NoteText", "NoteText");
            //PopulateRandomData();
            LockdownAdmiBasNotesDGV();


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




        // =====================  IMPORTANT: TEMPORARILY COMMENTED OUT  =====================
        // The method 'toolStripButton1_Click' has been commented out for TEMPORARY reasons.
        // THIS CODE IS REQUIRED FOR ADMISSION SUBMISSION FUNCTIONALITY.
        // >>>> YOU MUST UNCOMMENT THIS METHOD BEFORE FINAL BUILD OR RELEASE! <<<<
        // Failure to do so will break the admissions workflow. 
        // ===================================================================================
        private void toolStripButton1_Click(object sender, EventArgs e)
        {
            //    try
            //    {
            //        if (string.IsNullOrEmpty(AdmiDetSurnametxt.Text) ||
            //            string.IsNullOrEmpty(AdmiDetFornametxt.Text) ||
            //            string.IsNullOrEmpty(AdmiDetParContactNumbertxt.Text) ||
            //            string.IsNullOrEmpty(AdmiDetFAddr1txt.Text) ||
            //            string.IsNullOrEmpty(AdmiDetPostalCodetxt.Text))
            //        {
            //            throw new ApplicationException("111You have not completed mandatory fields. Mandatory Fields are listed below \n\nLegal Surname\nLegal Forename\nTelephone\nAddress Line 1\nPostalCode");
            //        }
            //        if (!AdmissionsValidations.IsValidUKPostcode(AdmiDetPostalCodetxt.Text))
            //        {
            //            throw new Exception("CSIMSHQ Encountered an error \n\nThe post code you have provided does not match the required format");
            //        }
            //        var parameters = new StudentAdmissionParameters
            //        {
            //            FirstName = AdmiDetFornametxt.Text,
            //            MiddleName = AdmiDetMidNmetxt.Text,
            //            LastName = AdmiDetSurnametxt.Text,
            //            DateOfBirth = AdmiDetDobdtp.Value,
            //            Gender = AdmiDetGenderCmb.Text,
            //            Nationality = AdmiDetReligion.Text,
            //            ProposedStartDate = AdmiDetProStartxt.Value,
            //            ResidencyStatus = AdmiDetResidStatcmb.Text,
            //            CreatedBy = AdmiDetFornametxt.Text,
            //            AddressLine1 = AdmiDetFAddr1txt.Text,
            //            AddressLine2 = AdmiDetFAddr2txt.Text,
            //            City = AdmiDetCitytxt.Text,
            //            County = AdmiDetCountyCmb.Text,
            //            PostalCode = AdmiDetPostalCodetxt.Text,
            //            Country = AdmiDetCountryCmb.Text,
            //            ParentName = AdmiDetParForeNametxt.Text,
            //            ParentAddress = AdmiDetParAddrDettxt.Text,
            //            RelationshipToApplicant = AdmiDetParRelationshipcmd.Text,
            //            PhoneNumber = AdmiDetParContactNumbertxt.Text,
            //            EmailAddress = AdmiDetParEmailAddresstxt.Text,
            //            Occupation = AdmiDetParOccupDettxt.Text,
            //            EmployerName = AdmiDetParEmpNameDettxt.Text,
            //            EmployerAddress = AdmiDetParEmpAddrDettxt.Text,
            //            ParentalResponsibility = ((int)AdmiDetParResponsibilitychk.CheckState),
            //            ParentsSeperated = ((int)AdmiDetParSepchk.CheckState),
            //            SchoolName = AdmiDetSchNametxt.Text,
            //            SchoolAddress = AdmiDetSchAddrtxt.Text,
            //            LastKeyStageCompleted = AdmiDetKeyStgAtxt.Text,
            //            TargetGrade = AdmiDetTargetGradetxt.Text,
            //            AttendancePercentage = decimal.Parse(AdmiDetAttendancetxt.Text),
            //            ContactName = AdmiDetTargetGradetxt.Text,
            //            RelationshipToApplicantEC = AdmiDetTargetGradetxt.Text,
            //            ECPhoneNumber = AdmiDetTargetGradetxt.Text,
            //            ECAlternatePhoneNumber = AdmiDetTargetGradetxt.Text,
            //            ECContactAddress = AdmiDetTargetGradetxt.Text
            //        };

            //        admissionData.SubmitStudentAdmission(parameters);
            //        if (!string.IsNullOrEmpty(localFormSetup.AdmissionNoteDetails))
            //        {
            //            admissionData.AddNotesFromAdvancedDataGridView(AdmiBasNotesDGV);
            //        }
            //    }
            //    catch (Exception ex)
            //    {
            //        KryptonExceptionCaptureDialog exceptionDialog = new KryptonExceptionCaptureDialog(ex, "An error occurred", true, true);
            //        exceptionDialog.ShowDialog();
            //    }
        }





        ///// <summary>
        ///// Calculates the age based on the date of birth and sets the age text.
        ///// </summary>
        //private void CalculateAndSetAge()
        //{
        //    DateTime dob = AdmiDetDobdtp.Value;
        //    DateTime now = DateTime.Now;

        //    int years = now.Year - dob.Year;
        //    int months = now.Month - dob.Month;

        //    if (months < 0)
        //    {
        //        years--;
        //        months += 12;
        //    }

        //    AdmiDetAgetxt.Text = $"{years} Years {months} Months";
        //}


        //### METHOD DEFUNCT ###
        //----------------------
        //private void AdmiDetDobdtp_Leave(object sender, EventArgs e)
        //{
        //    CalculateAndSetAge();
        //  
        //}

        private void AdmiDetECMedContxt_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void toolStripButton3_Click(object sender, EventArgs e)
        {
            
            //PopulateControlsWithRandomData();
        }
        private void PopulateRandomData()
        {
           // AdmiBasNotesDGV.Columns.Add("NoteText", "NoteText");
           //
           //
           // var random = new Random();
           // var names = new List<string> { "John Doe", "Jane Smith", "Alice Johnson", "Bob Brown" };
           //
           // for (int i = 0; i < 10; i++)
           // {
           //     var rowIndex = AdmiBasNotesDGV.Rows.Add();
           //     var row = AdmiBasNotesDGV.Rows[rowIndex];
           //     row.Cells["NoteText"].Value = names[random.Next(names.Count)];
           //
           // }
        }
        private void panel2_Paint(object sender, PaintEventArgs e)
        {
            // Method intentionally left empty.
        }

        private void AdmiDetSchoolMedschk_CheckStateChanged(object sender, EventArgs e)
        {
            //----------------CODE REMOVED FOR BUILD -------------------
            //if (AdmiDetSchoolMedschk.CheckState == CheckState.Checked)
            //{
            //    KryptonMessageBox.Show("By checking this box, you authorize the school to administer medication to the student. Please note that the school will not be held responsible for any adverse effects or incorrect administration of medication.",
            //        "Authorization Notice", KryptonMessageBoxButtons.OK, KryptonMessageBoxIcon.Warning, KryptonMessageBoxDefaultButton.Button3);
            //}
        }

        private void AdmiDetMidNmetxt_TextChanged(object sender, EventArgs e)
        {

        }

        private void AdmiAddressDetTab_Click(object sender, EventArgs e)
        {
            
        }

        private void AdmiDetFAddr1txt_TextChanged(object sender, EventArgs e)
        {

        }
        /// <summary>
        /// Populates the form controls with random data for testing purposes.
        /// </summary>
        private void PopulateControlsWithRandomData()
        {
        //    Random random = new Random();

        //    // Method to generate a random string
        //    string GenerateRandomString(int length)
        //    {
        //        const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
        //        return new string(Enumerable.Repeat(chars, length)
        //          .Select(s => s[random.Next(s.Length)]).ToArray());
        //    }

        //    // Method to generate a random date
        //    DateTime GenerateRandomDate()
        //    {
        //        DateTime start = new DateTime(2000, 1, 1,0,0,0,DateTimeKind.Utc);
        //        DateTime end = DateTime.Now;
        //        int range = (end - start).Days;
        //        return start.AddDays(random.Next(range));
        //    }

        //    // Populate controls with random data
        //    AdmiDetFornametxt.Text = GenerateRandomString(10);
        //    AdmiDetMidNmetxt.Text = GenerateRandomString(10);
        //    AdmiDetSurnametxt.Text = GenerateRandomString(10);
        //    AdmiDetDobdtp.Value = GenerateRandomDate();
        //    AdmiDetGenderCmb.SelectedIndex = random.Next(0, AdmiDetGenderCmb.Items.Count);
        //    AdmiDetReligion.SelectedIndex = random.Next(0, AdmiDetReligion.Items.Count);
        //    AdmiDetProStartxt.Value = GenerateRandomDate();
        //    AdmiDetResidStatcmb.SelectedIndex = random.Next(0, AdmiDetResidStatcmb.Items.Count);
        //    AdmiDetFAddr1txt.Text = GenerateRandomString(15);
        //    AdmiDetFAddr2txt.Text = GenerateRandomString(15);
        //    AdmiDetCitytxt.Text = GenerateRandomString(10);
        //    AdmiDetCountyCmb.SelectedIndex = random.Next(0, AdmiDetCountyCmb.Items.Count);
        //    AdmiDetPostalCodetxt.Text = "AB12 3CD"; // Example of a valid UK postcode
        //    AdmiDetCountryCmb.SelectedIndex = random.Next(0, AdmiDetCountryCmb.Items.Count);
        //    AdmiDetParForeNametxt.Text = GenerateRandomString(10);
        //    AdmiDetParAddrDettxt.Text = GenerateRandomString(15);
        //    AdmiDetParRelationshipcmd.SelectedIndex = random.Next(0, AdmiDetParRelationshipcmd.Items.Count);
        //    AdmiDetParContactNumbertxt.Text = GenerateRandomString(10);
        //    AdmiDetParEmailAddresstxt.Text = $"{GenerateRandomString(5)}@example.com";
        //    AdmiDetParOccupDettxt.Text = GenerateRandomString(10);
        //    AdmiDetParEmpNameDettxt.Text = GenerateRandomString(10);
        //    AdmiDetParEmpAddrDettxt.Text = GenerateRandomString(15);
        //    AdmiDetParResponsibilitychk.Checked = random.Next(2) == 0;
        //    AdmiDetParSepchk.Checked = random.Next(2) == 0;
        //    AdmiDetSchNametxt.Text = GenerateRandomString(10);
        //    AdmiDetSchAddrtxt.Text = GenerateRandomString(15);
        //    AdmiDetKeyStgAtxt.Text = GenerateRandomString(5);
        //    AdmiDetTargetGradetxt.Text = GenerateRandomString(5);
        //    AdmiDetAttendancetxt.Text = random.Next(0, 101).ToString();
        //    AdmiDetTargetGradetxt.Text = GenerateRandomString(10);
        //    AdmiDetParRelationshipcmd.SelectedIndex = random.Next(0, AdmiDetParRelationshipcmd.Items.Count);
        //    AdmiDetTargetGradetxt.Text = GenerateRandomString(10);
        //    AdmiDetTargetGradetxt.Text = GenerateRandomString(10);
        //    AdmiDetTargetGradetxt.Text = GenerateRandomString(15);
        }

        private void AdmiDetDobdtp_Leave_1(object sender, EventArgs e)
        {
           
        }

        private void toolStripButton4_Click(object sender, EventArgs e)
        {
            NewAdmissionNote newAdmissionNote = new NewAdmissionNote();
            newAdmissionNote.ShowDialog();
            //admissionData.AddNotesFromAdvancedDataGridView(AdmiBasNotesDGV);
        }

        private void AdmiPersonDetTab_Click(object sender, EventArgs e)
        {

        }
        public void AddAdmissionNoteRow(string noteDetails)
        {

            //if (AdmiBasNotesDGV.Columns.Count == 0)
            //{
                //AdmiBasNotesDGV.Columns.Add("NoteDetails", "Note Details");
                //AdmiBasNotesDGV.Columns.Add("CreatedBy", "Created By");
                //AdmiBasNotesDGV.Columns.Add("CreatedDate", "Created Date");
            //}

            //if (!string.IsNullOrEmpty(noteDetails))
            //{
                //AdmiBasNotesDGV.Rows.Add(noteDetails, "CSIMS.HQ", DateTime.Now.ToString("dd/MM/yy HH:mm:ss"));
                
            //}
            //localFormSetup.AdmissionNoteDetails = null;
        }
        private void LockdownAdmiBasNotesDGV()
        {
            //AdmiBasNotesDGV.AllowUserToAddRows = false;
            //AdmiBasNotesDGV.AllowUserToDeleteRows = false;
            //AdmiBasNotesDGV.AllowUserToOrderColumns = false;
            //AdmiBasNotesDGV.ReadOnly = true;
            //AdmiBasNotesDGV.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            //AdmiBasNotesDGV.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
        }

        private void AdmiDetDobdtp_Leave(object sender, EventArgs e)
        {
            // Call the base class method, passing the specific controls
            CalculateAndSetAge(AdmiDetDobdtp.Value, AdmiDetAgetxt);
                                                                                                       
        }

        private void kryptonLabel9_Click_1(object sender, EventArgs e)
        {

        }

        private void kryptonButton1_Click_2(object sender, EventArgs e)
        {
            AddNewAddress addNewAddress = new AddNewAddress();
            addNewAddress.ShowDialog();
        }
        // Fix for CS0111: Renamed one of the duplicate methods to resolve the conflict.
        // Fix for SPELL: Renamed "Dobdtp" to "DateOfBirthPicker" for better readability and to address the spelling issue.

        //private void AdmiDetDateOfBirthPicker_ValueChanged(object sender, EventArgs e)
        //{
        //    // Call the base class method, passing the specific controls
        //    CalculateAndSetAge(AdmiDetDobdtp.Value, AdmiDetAgetxt);
        //}


    }
}

 