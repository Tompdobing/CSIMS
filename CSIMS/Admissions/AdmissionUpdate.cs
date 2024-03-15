using CSIMS.BusinessLogic.DataLayer;
using CSIMS.BusinessLogic.SettingsManager;
using Krypton.Toolkit;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CSIMS.Admissions
{
    public partial class AdmissionUpdate : KryptonForm
    {
        #region Declarations
        static readonly GlobalFormSetup GlobalFormSetup = new GlobalFormSetup();
        static readonly localFormSetup localFormSetup = new localFormSetup();
        static readonly ControlSetup controlSetup = new ControlSetup();
        static readonly AdmissionsData admissionData = new AdmissionsData();
        static readonly AdmissionsValidations admissionValidations = new AdmissionsValidations();
        #endregion

        public AdmissionUpdate()
        {
            InitializeComponent();
            FormSetup();
        }

        void AdmissionUpdate_Load(object sender, EventArgs e)
        {

        }

        void FormSetup()
        {
            GlobalFormSetup.StaticFormSettings(this);
            GlobalFormSetup.DynamicFormSettings(this, "Update Admission : Classification: Restricted : Area: Staff/Admin");
            localFormSetup.SetFormIcon(this);
        }
    }
}