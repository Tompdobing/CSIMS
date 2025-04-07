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
    public partial class AdmissionSearch : KryptonForm
    {
        #region Declarations
        private static readonly GlobalFormSetup GlobalFormSetup = new GlobalFormSetup();
        private static readonly localFormSetup localFormSetup = new localFormSetup();
        //private static readonly TeacherIDManager teacherIDManager = new TeacherIDManager();
        private static readonly ControlSetup controlSetup = new ControlSetup();
        private static readonly AdmissionsData admissionsDataAccess = new AdmissionsData();
        private static readonly StudentIDManager studentIDManager = new StudentIDManager();
        //private KryptonCheckBox selectAllCheckBox;
        #endregion

        public AdmissionSearch()
        {
           InitializeComponent();
            kryptonDataGridView1.CellClick += kryptonDataGridView1_CellClick;
            kryptonDataGridView1.DataError += kryptonDataGridView1_DataError; // Add this line
        }

        private void AdmissionsOverview_Load(object sender, EventArgs e)
        {
            FormSetup();
        }
        private void kryptonDataGridView1_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            // Handle the data error event to prevent the default error dialog
            if (e.Exception is FormatException)
            {
                e.ThrowException = false;
            }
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
            kryptonDataGridView1.CellClick += kryptonDataGridView1_CellClick; // Reattach the event handler
        }

        private void SetControlFormat()
        {
            foreach (Label item in groupBox1.Controls.OfType<Label>())
            {
                item.Font = new Font("Trebuchet MS", 10, FontStyle.Regular);
            }
        }

        public static void DisableComboBoxIfEmpty(KryptonComboBox comboBox1, KryptonComboBox comboBox2)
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

        private void AdmiViewSearbnt_Click(object sender, EventArgs e)
        {
            // Check if both Forename and Surname are empty
            //if (string.IsNullOrWhiteSpace(AdmisOvwForenametxt.Text) && string.IsNullOrWhiteSpace(AdmisOvwSurnametxt.Text))
            //{
            //    KryptonMessageBox.Show("Both Forename and Surname cannot be empty.", "Input Validation Error", KryptonMessageBoxButtons.OK, KryptonMessageBoxIcon.Warning);
            //    return; // Exit the method if validation fails
            //}

            // Proceed with the search if validation passes
            admissionsDataAccess.GetStudentAdmissionsForSearch(kryptonDataGridView1, AdmisOvwForenametxt.Text, AdmisOvwSurnametxt.Text, AdmisOvvrAdmiTypecmb.Text, AdmisOvvrStatuscmb.Text);
            HighlightEmptyCells(kryptonDataGridView1);
        }

        private void HighlightEmptyCells(KryptonDataGridView dataGridView)
        {
            foreach (DataGridViewRow row in dataGridView.Rows)
            {
                foreach (DataGridViewCell cell in row.Cells)
                {
                    if (cell.Value == null || string.IsNullOrEmpty(cell.Value.ToString()))
                    {
                        cell.Style.BackColor = Color.LightGoldenrodYellow;
                        cell.Style.ForeColor = Color.Gray;
                        cell.Value = "NULL";
                    }
                }
            }
        }

        // Change the static reference to an instance reference
        private void kryptonDataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Check if the clicked cell is in the "Edit" button column
            if (e.ColumnIndex == kryptonDataGridView1.Columns["EditButton"].Index && e.RowIndex >= 0)
            {
                // Get the data from the selected row
                DataGridViewRow selectedRow = kryptonDataGridView1.Rows[e.RowIndex];
                int admissionsID = Convert.ToInt32(selectedRow.Cells["AdmissionID"].Value); // Adjust the column name as needed

                // Store the admissionsID in the StudentIDManager instance
                studentIDManager.AdmissionID = admissionsID;

                // Open the edit form or perform the edit action
                EditStudent(admissionsID);
            }
        }

        private static void EditStudent(int studentName)
        {
            // Implement the logic to edit the student
            // For example, open a new form with the student details
            MessageBox.Show($"Editing student: {studentName}");
        }

    }
}
