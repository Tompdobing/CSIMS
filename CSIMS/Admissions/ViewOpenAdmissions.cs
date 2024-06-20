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
    public partial class ViewOpenAdmissions : KryptonForm
    {
        #region Declarations
        static readonly GlobalFormSetup GlobalFormSetup = new GlobalFormSetup();
        static readonly localFormSetup localFormSetup = new localFormSetup();
        static readonly ControlSetup controlSetup = new ControlSetup();
        static readonly AdmissionsData admissionData = new AdmissionsData();
        static readonly AdmissionsValidations admissionValidations = new AdmissionsValidations();
        #endregion

        public ViewOpenAdmissions()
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
            admissionData.PopulateAdmissionstoDataGridView(admisOpendgv);

            int totalRows = admisOpendgv.RowCount;

            // Count rows where Status is Accepted
            int acceptedRows = 0;
            int overduereview = 0;
            foreach (DataGridViewRow row in admisOpendgv.Rows)
            {
                
                if (row.Cells["AdmissionName"].Value.ToString() == "Accepted")
                {
                    acceptedRows++;
                }
            }
            // Count rows where ReviewDate is in the past
            int pastReviewDateRows = 0;
            foreach (DataGridViewRow row in admisOpendgv.Rows)
            {
                DateTime reviewDate;
                if (DateTime.TryParse(row.Cells["ReviewDate"].Value.ToString(), out reviewDate))
                {
                    if (reviewDate < DateTime.Now)
                    {
                        pastReviewDateRows++;
                    }
                }
            }
            
            admisneedsreviewlbl.Text = "Review Date Elapsed Count: " + pastReviewDateRows.ToString();
            rowcountlbl.Text = "Total Admissions: " + totalRows + " | Accepted Admissions: " + acceptedRows;
            admisyearlbl.Text = "Admissions for " + DateTime.Now.Year;
           
            //admisOpendgv.ReadOnly = true;

            // Create a new DataGridViewCheckBoxColumn
            DataGridViewCheckBoxColumn checkboxColumn = new DataGridViewCheckBoxColumn();
            checkboxColumn.HeaderText = "Column Name";
            checkboxColumn.Width = 50;
            checkboxColumn.Name = "CheckboxColumn";
            checkboxColumn.ReadOnly = false; // This makes the checkbox column editable

            // Insert the checkbox column at the first position of DataGridView
            admisOpendgv.Columns.Insert(0, checkboxColumn);
            foreach (DataGridViewColumn column in admisOpendgv.Columns)
            {
                if (column.Name != "CheckboxColumn")
                {
                    column.ReadOnly = true;
                }
            }



        }
    }
}