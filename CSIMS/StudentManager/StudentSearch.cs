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
using Krypton.Toolkit.Suite.Extended.Core;
namespace CSIMS.StudentManager
{
    public partial class StudentSearch : KryptonForm
    {
        #region Declarations
        private static readonly GlobalFormSetup GlobalFormSetup = new GlobalFormSetup();
        private static readonly localFormSetup localFormSetup = new localFormSetup();
        private static readonly TeacherIDManager teacherIDManager = new TeacherIDManager();
        private static readonly ControlSetup controlSetup = new ControlSetup();
        
        #endregion

        public StudentSearch()
        {
            InitializeComponent();
            FormSetup();
        }

        private void FormSetup()
        {
            GlobalFormSetup.StaticFormSettings(this);
            GlobalFormSetup.DynamicFormSettings(this, "Student Centre : Classification: Restricted");
            localFormSetup.SetFormIcon(this);
            //GlobalFormSetup.SetTextBoxBackColor(this);

            controlSetup.PopulateFormNames(searchFormcmb);
        }

        private void StudentSearch_Load(object sender, EventArgs e)
        {
            // Method intentionally left empty.
        }

        private void kryptonButton1_Click(object sender, EventArgs e)
        {
            // Method intentionally left empty.
        }
    }



}
