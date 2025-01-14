using CSIMS.BusinessLogic.DataLayer;
using CSIMS.BusinessLogic.GlobalIDManager;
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
    public partial class UpdateAdmissions : KryptonForm
    {
        #region Declarations
        private static readonly GlobalFormSetup GlobalFormSetup = new GlobalFormSetup();
        private static readonly localFormSetup localFormSetup = new localFormSetup();
        private static readonly TeacherIDManager teacherIDManager = new TeacherIDManager();
        private static readonly ControlSetup controlSetup = new ControlSetup();
        private static readonly AdmissionsData admissionsDataAccess = new AdmissionsData();
        #endregion
        public UpdateAdmissions()
        {
            InitializeComponent();
        }

        private void UpdateAdmissions_Load(object sender, EventArgs e)
        {
            FormSetup();
        }

        private void FormSetup()
        {
            GlobalFormSetup.StaticFormSettings(this);
            GlobalFormSetup.DynamicFormSettings(this, "Admissions Overview : Classification: Restricted");
            localFormSetup.SetFormIcon(this);
            controlSetup.GetAdmissionStatus(AdmisEditStatuscmb);


        }
    }
}
