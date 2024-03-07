using CSIMS.BusinessLogic.DataLayer;
using CSIMS.BusinessLogic.SettingsManager;
using Krypton.Toolkit;
using Krypton.Toolkit.Suite.Extended.Core;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Windows.Forms;
using Label = System.Windows.Forms.Label;


namespace CSIMS.Admissions
{
    public partial class NewAdmission : KryptonForm
    {
        #region Declarations
        private static readonly GlobalFormSetup GlobalFormSetup = new GlobalFormSetup();
        private static readonly localFormSetup localFormSetup = new localFormSetup();
        private static readonly ControlSetup controlSetup = new ControlSetup();
        private static readonly AdmissionsData admissionData = new AdmissionsData();
        #endregion

        public NewAdmission()
        {
            InitializeComponent();
            FormSetup();

        }
        

        private void NewAdmission_Load(object sender, EventArgs e)
        {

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
            controlSetup.PopulateGenderCombobox(admisgendercmb);
            controlSetup.PopulateDeviceType(admisdevicecmb);
            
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

        private void kryptonTextBox2_MouseHover(object sender, EventArgs e)
        {
            
        }

        private void kryptonButton1_Click(object sender, EventArgs e)
        {
            admissionData.SubmitStudentAdmission(surnametxt, admisfornametxt, admisgendercmb, admidob, admisdevicecmb, admislocationtxt, admisTelephonetxt, kryptonCheckBox1, admisaddrl1, admisaddrl2, admiscountytxt, admispostaltxt);
        }
    }
}
