using CSIMS.BusinessLogic.DataLayer;
using CSIMS.BusinessLogic.SettingsManager;
using Krypton.Toolkit;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace CSIMS.Admissions.Reporting
{
    public partial class AdmissionRecord : KryptonForm
    {
        #region Declarations
        private static readonly GlobalFormSetup GlobalFormSetup = new GlobalFormSetup();
        private static readonly localFormSetup localFormSetup = new localFormSetup();
        private static readonly ControlSetup controlSetup = new ControlSetup();
        private static readonly AdmissionsData admissionData = new AdmissionsData();
        
        #endregion


        public AdmissionRecord()
        {
            InitializeComponent();
        }

        private void AdmissionRecord_Load(object sender, EventArgs e)
        {
            FormSetup("View Admission Record : Classification: Highly Restricted : Area: Staff/Office");
        }
 
        protected void FormSetup(string dynamicSettings)
        {
            admirecadv.Text = controlSetup.getControlValue("admirecadv");
            admirectitle.Text = controlSetup.getControlValue("admirectitle");
            GlobalFormSetup.StaticFormSettings(this);
            GlobalFormSetup.DynamicFormSettings(this, dynamicSettings);
            localFormSetup.SetFormIcon(this);
            gen();
            LableSetup();
            admirectitle.Font = new Font("Trebuchet MS", 10, FontStyle.Bold);
        }



        /// <summary>
        /// Generates a two-column layout in the TableLayoutPanel with column names and corresponding values from the database.
        /// The first column contains the column names from the database table, and the second column contains the corresponding values.
        /// </summary>
        private void gen()
        {
            // Assuming you have a method that retrieves data from the database and returns a DataTable.
            DataTable dt = admissionData.GetDataFromDatabase();

            // Clear the TableLayoutPanel if it contains any controls.
            tableLayoutPanel1.Controls.Clear();

            // Set the column count to 2 (one for column names, one for values).
            tableLayoutPanel1.ColumnCount = 2;

            foreach (DataRow row in dt.Rows)
            {
                foreach (DataColumn column in dt.Columns)
                {
                    // Existing code...

                    // Add a label for the column name.
                    Label columnNameLabel = new Label()
                    {
                        Text = column.ColumnName,
                        AutoSize = true,
                        Font = new Font("Arial", 12, FontStyle.Bold)
                    };
                    tableLayoutPanel1.Controls.Add(columnNameLabel);

                    // Add a label for the value.
                    Label valueLabel = new Label()
                    {
                        Text = row[column].ToString(),
                        AutoSize = true,
                        Font = new Font("Arial", 12, FontStyle.Regular)
                    };
                    tableLayoutPanel1.Controls.Add(valueLabel);
                    tableLayoutPanel1.AutoSize = false;
                    //AutoSize = false;
                }
            }
        }

        private void LableSetup()
        {

            // Remove all anchors to allow the label to be centered
            admirectitle.Anchor = AnchorStyles.None;

            // Center the label within the form
            admirectitle.Location = new Point((this.ClientSize.Width - admirectitle.Width) / 2, admirectitle.Location.Y);

            // Make the label move to the center of the form whenever the form is resized
            this.Layout += (sender, e) => { admirectitle.Location = new Point((this.ClientSize.Width - admirectitle.Width) / 2, admirectitle.Location.Y); };

            

        }

    }
}
