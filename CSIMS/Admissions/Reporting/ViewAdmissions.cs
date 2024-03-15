using CSIMS.BusinessLogic.DataLayer;
using CSIMS.BusinessLogic.SettingsManager;
using Krypton.Toolkit;
using Krypton.Toolkit.Suite.Extended.AdvancedDataGridView;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace CSIMS.Admissions
{
    public partial class ViewAdmissions : KryptonForm
    {
        #region Declarations
        private static readonly GlobalFormSetup GlobalFormSetup = new GlobalFormSetup();
        private static readonly localFormSetup localFormSetup = new localFormSetup();
        private static readonly ControlSetup controlSetup = new ControlSetup();
        private static readonly AdmissionsData admissionData = new AdmissionsData();
        private static readonly AdmissionsValidations admissionValidations = new AdmissionsValidations();
        
        #endregion

        public ViewAdmissions()
        {
            InitializeComponent();
            
        }

        private void ViewAdmissions_Load(object sender, EventArgs e)
        {
            FormSetup();
          

        }

        private void FormSetup() 
        {
            GlobalFormSetup.StaticFormSettings(this);
            GlobalFormSetup.DynamicFormSettings(this, "View Admissions : Classification: Restricted : Area: Staff/Teacher");
            localFormSetup.SetFormIcon(this);
            admisViewWelcomelbl.Text = controlSetup.getControlValue(admisViewWelcomelbl.Name);
            admissionData.GetAllStudentAdmissions(admisalladmisdgv);
            admisalladmisdgv.CellFormatting += admisalladmisdgv_CellFormatting;

        }

        private void admisalladmisdgv_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {

            if (e.Value == DBNull.Value || e.Value == "")
            {
                e.Value = "NULL";
                e.FormattingApplied = true;
                e.CellStyle.BackColor = Color.LightYellow;
            }
        }

        private void admisalladmisdgv_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            using (SolidBrush b = new SolidBrush(admisalladmisdgv.RowHeadersDefaultCellStyle.ForeColor))
            {
                e.Graphics.DrawString((e.RowIndex + 1).ToString(), e.InheritedRowStyle.Font, b, e.RowBounds.Location.X + 10, e.RowBounds.Location.Y + 4);
            }
        }
    }
}
