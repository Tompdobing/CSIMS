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
    public partial class AdmissionsOverview : KryptonForm
    {
        #region Declarations
        private static readonly GlobalFormSetup GlobalFormSetup = new GlobalFormSetup();
        private static readonly localFormSetup localFormSetup = new localFormSetup();
        private static readonly TeacherIDManager teacherIDManager = new TeacherIDManager();
        private static readonly ControlSetup controlSetup = new ControlSetup();

        #endregion
        public AdmissionsOverview()
        {
            InitializeComponent();
            
        }

        private void AdmissionsOverview_Load(object sender, EventArgs e)
        {
            FormSetup();
        }
        private void FormSetup()
        {
            GlobalFormSetup.StaticFormSettings(this);
            GlobalFormSetup.DynamicFormSettings(this, "Admissions Overview : Classification: Restricted");
            localFormSetup.SetFormIcon(this);
            controlSetup.PopulateSearchAdmissionsCombos(AdmisOvvrAdmiTypecmb, AdmisOvvrStatuscmb);
            SetControlFormat();
            DisableComboBoxIfEmpty(AdmisOvvrAdmiTypecmb, AdmisOvvrStatuscmb);
        }

        private void AdmiViewresettxt_Click(object sender, EventArgs e)
        {
            Controls.Clear();
            InitializeComponent();
            FormSetup();
        }

        private void SetControlFormat()
        {
            foreach (Label item in groupBox1.Controls.OfType<Label>())
            {
                item.Font = new Font("Trebuchet MS", 10, FontStyle.Regular);
            }
        }

        public void DisableComboBoxIfEmpty(KryptonComboBox comboBox1, KryptonComboBox comboBox2)
        {
            bool comboBox1HasValidItems = false;
            bool comboBox2HasValidItems = false;

            foreach (var item in comboBox1.Items)
            {
                if (!string.IsNullOrEmpty(item.ToString()))
                {
                    comboBox1HasValidItems = true;
                    break;
                }
            }

            foreach (var item in comboBox2.Items)
            {
                if (!string.IsNullOrEmpty(item.ToString()))
                {
                    comboBox2HasValidItems = true;
                    break;
                }
            }

            comboBox1.Enabled = comboBox1HasValidItems;
            comboBox2.Enabled = comboBox2HasValidItems;
        }
    }
}
