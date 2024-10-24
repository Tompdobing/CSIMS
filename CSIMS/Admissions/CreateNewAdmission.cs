using CSIMS.BusinessLogic.DataLayer;
using CSIMS.BusinessLogic.SettingsManager;
using CSIMS.BusinessLogic.Validator;
using Krypton.Toolkit;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace CSIMS.Admissions
{
    public partial class CreateNewAdmission : KryptonForm
    {
        #region Declarations

        private static readonly GlobalFormSetup GlobalFormSetup = new GlobalFormSetup();
        private static readonly localFormSetup localFormSetup = new localFormSetup();
        private static readonly ControlSetup controlSetup = new ControlSetup();
        private static readonly AdmissionsData admissionData = new AdmissionsData();
        private static readonly AdmissionsValidations admissionValidations = new AdmissionsValidations();
        private static readonly EntryValidator entryValidator = new EntryValidator();


        #endregion
        public CreateNewAdmission()
        {
            InitializeComponent();
            FormLoad();
        }

        private void CreateNewAdmission_Load(object sender, EventArgs e)
        {
            // Method intentionally left empty.
            naviGroup1.Show();
        }
        private void FormLoad()
        {
            GlobalFormSetup.StaticFormSettings(this);
            GlobalFormSetup.DynamicFormSettings(this, "Admissions - Submit : Classification: Restricted : Area: Staff@/Admin");
            localFormSetup.SetFormIcon(this);
            

        }
       
        }


    }

