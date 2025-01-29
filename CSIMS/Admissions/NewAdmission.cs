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
            
        }

        private void admidob_ValueChanged(object sender, EventArgs e)
        {

            
        }

        private void CalculateAndSetAge(KryptonDateTimePicker datePicker, Label ageLabel)
        {
          
        }


        private void kryptonButton1_Click(object sender, EventArgs e)
        {
            // Method intentionally left empty.
        }

        private void admidob_Validating(object sender, CancelEventArgs e)
        {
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
            

        }

        private void admisfornametxt_Enter(object sender, EventArgs e)
        {
            
        }

        private void admislocationtxt_Enter(object sender, EventArgs e)
        {
           
        }


        private void admisTelephonetxt_Enter(object sender, EventArgs e)
        {
            
        }

        private void admisaddrl1_Enter(object sender, EventArgs e)
        {
            
        }

        private void admisaddrl2_Enter(object sender, EventArgs e)
        {
   
        }

        private void admiscountytxt_Enter(object sender, EventArgs e)
        {
      
        }

        private void admispostaltxt_Enter(object sender, EventArgs e)
        {
           




        }

        private void kryptonButton2_Click(object sender, EventArgs e)
        {
            // Method intentionally left empty.
        }

        private void ResetForm()
        {
            
        }

        private void admisnotes_TextChanged(object sender, EventArgs e)
        {
           
        }

        private void basicdetailsgpbx_Enter(object sender, EventArgs e)
        {
            // Method intentionally left empty.
        }

        private void toolStripButton1_Click(object sender, EventArgs e)
        {
           

        }

        private void toolStripButton2_Click(object sender, EventArgs e)
        {
            ResetForm();
        }
    }
}
// Path: CSIMS/Admissions/AdmissionSearch.cs
