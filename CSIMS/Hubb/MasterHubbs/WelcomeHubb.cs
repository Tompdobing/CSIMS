using CSIMS.Administration.ITManagement;

using CSIMS.Admissions;
using CSIMS.BusinessLogic.GlobalIDManager;
using CSIMS.BusinessLogic.SettingsManager;
using CSIMS.CSIMSHQ;
using CSIMS.Maintenance;
using CSIMS.Maintenance.Manager;
using CSIMS.StudentManager;
using Krypton.Toolkit;
using Krypton.Toolkit.Suite.Extended.Developer.Utilities;
using Krypton.Toolkit.Suite.Extended.Messagebox;
using System;
using System.Drawing;
using System.Windows.Forms;

using ExtendedMessageBoxCustomButtonOptions = Krypton.Toolkit.Suite.Extended.Developer.Utilities.ExtendedMessageBoxCustomButtonOptions;
using ExtendedMessageBoxButtons = Krypton.Toolkit.Suite.Extended.Messagebox.ExtendedMessageBoxButtons; // Update alias to match the correct namespace
using ExtendedKryptonMessageBoxIcon = Krypton.Toolkit.Suite.Extended.Messagebox.ExtendedKryptonMessageBoxIcon;

namespace CSIMS
{
    public partial class WelcomeHubb : KryptonForm
    {
        #region Declarations

        private static readonly GlobalFormSetup GlobalFormSetup = new GlobalFormSetup();
        private static readonly localFormSetup localFormSetup = new localFormSetup();
        private static readonly TeacherIDManager teacherIDManager = new TeacherIDManager();
        private static readonly MaintenanceDataLayer MaintenanceDataLayer = new MaintenanceDataLayer();
        // S1144: Remove the unused private field 'hQDatabaseAdministration'.
        // private static readonly HQDatabaseAdministration hQDatabaseAdministration = new HQDatabaseAdministration();

        #endregion Declarations

        public WelcomeHubb()
        {
            InitializeComponent();
            FormSetup();
            KeyPreview = true;
            KeyDown += WelcomeHubb_KeyDown;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Method intentionally left empty.
        }

        #region FormSetup

        private void FormSetup()
        {
            GlobalFormSetup.StaticFormSettings(this);
            GlobalFormSetup.DynamicFormSettings(this, "Welcome Hubb : Classification: Restricted");
            localFormSetup.SetFormIcon(this);

            string server;
            string database;
            FormManagerLoad(out server, out database);
            teacherIDManager.Username = "IT Development";
            toolStripStatusLabel1.Text = "Server:" + server + " Database:" + database + " Username:" + teacherIDManager.Username;
        }

        /// Loads the form manager and retrieves the server and database information.
        /// </summary>
        /// <param name="server">The server name.</param>
        /// <param name="database">The database name.</param>
        /// <remarks>
        /// This method retrieves the server and database information from the connection string and assigns them to the <paramref name="server"/> and <paramref name="database"/> parameters.
        /// If the application is in maintenance mode, it displays the maintenance window.
        /// </remarks>
        /// <seealso cref="MaintenanceDataLayer.CheckIfInMaintenance"/>
        /// <seealso cref="MaintenanceWindow"/>
        /// <seealso cref="MaintenanceWindow_FormClosed"/>
        /// <seealso cref="GlobalSettings.ConnectionString"/>
        /// <workitem number="364">Enhancement</workitem>
        private void FormManagerLoad(out string server, out string database)
        {
            string connectionString = GlobalSettings.ConnectionString;
            System.Data.SqlClient.SqlConnectionStringBuilder builder = new System.Data.SqlClient.SqlConnectionStringBuilder();
            builder.ConnectionString = connectionString;

            server = builder.DataSource.ToString(); // Server name
            database = builder.InitialCatalog.ToString(); // Database name
            if (MaintenanceDataLayer.CheckIfInMaintenance())
            {
                MaintenanceWindow maintenanceWindow = new MaintenanceWindow();
                maintenanceWindow.FormClosed += MaintenanceWindow_FormClosed;
                maintenanceWindow.ShowDialog();
            }
        }

        #endregion FormSetup

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string message = "Are you sure you wish to exit? Any open work will not be saved!";
            string caption = "Are you sure?";
            DialogResult result;

            result = KryptonMessageBox.Show(message, caption, KryptonMessageBoxButtons.YesNo, KryptonMessageBoxIcon.Question, KryptonMessageBoxDefaultButton.Button3);
            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void studentServicesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Method intentionally left empty.
        }

        private void WelcomeHubb_KeyDown(object sender, KeyEventArgs e)
        {
            // Method intentionally left empty.
        }

        private void MaintenanceWindow_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }

        private void reporitngToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // This method is intentionally left empty because the reporting functionality is not yet implemented.
            // Future implementation will go here.
        }

        private void searchForStudentF3ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            StudentSearch studentSearch = new StudentSearch();
            studentSearch.ShowDialog();
        }

        private void kryptonButton1_Click(object sender, EventArgs e)
        {
            ApplicationUtilities.UnderConstruction();
        }

        private void newAdmissionToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CreateNewAdmission createNewAdmission = new CreateNewAdmission();
            createNewAdmission.ShowDialog();
        }

        private void toolStripMenuItem1_Click(object sender, EventArgs e)
        {
            // Method intentionally left empty.
        }

        private void viewAllAdmissionsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ApplicationUtilities.UnderConstruction();
        }

        private void admissionRecordToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Method intentionally left empty.
        }

        private void updateAdmissionToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ApplicationUtilities.UnderConstruction();
        }

        private void viewAdmissionsByYearToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ApplicationUtilities.UnderConstruction();
        }

        private void viewOpenAdmissionsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ApplicationUtilities.UnderConstruction();
        }

        private void newadmissionsImToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CSIMSAppAssembly assembly = new CSIMSAppAssembly();
            assembly.ShowDialog();
        }

        private void reportingToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ApplicationUtilities.UnderConstruction();
            // S125: Remove this commented out code.
        }

        private void testToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // S1186: Method intentionally left empty.
        }

        private void resetAdmissionsStructureToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ApplicationUtilities.UnderConstruction();
            // S125: Remove this commented out code.
        }

        private void testBuildFormToolStripMenuItem_Click(object sender, EventArgs e)
        {
            TestBuildForm testBuildForm = new TestBuildForm();
            testBuildForm.ShowDialog();
        }

        private void testFormToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Temp1 temp1 = new Temp1();
            temp1.ShowDialog();
        }

        private void logoutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Confirm logout
            string message = "Are you sure you want to logout?";
            string caption = "Confirm Logout";
            DialogResult result = KryptonMessageBox.Show(message, caption, KryptonMessageBoxButtons.YesNo, KryptonMessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                // Open the login form
                CSIMSLogin loginForm = new CSIMSLogin();
                loginForm.Show();

                // Close the current form
                this.Close();
            }
        }

        private void testFuncoinToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // S1186: Method intentionally left empty.
            CustomUnderConstruction("Test Message","under Construction Test", new Font("Arial", 12, FontStyle.Bold));
        }

        // Custom version of UnderConstruction with error fixes for C# 7.3 and correct icon type
        public static void CustomUnderConstruction(
    string message = null,
    string caption = "Custom Under Construction",
    Font typeface = null)
        {
            Image _underConstruction = Properties.Resources.cogwheel;

            if (message == null)
            {
                message = "This feature is not available yet. Please check back in a future update.\n(You can customize this message in CustomUnderConstruction.)";
            }

            if (caption == null)
            {
                caption = "Custom Under Construction";
            }

            // Specify the exact overload by including all required parameters explicitly
            KryptonMessageBoxExtended.Show(
                message,
                caption,
                ExtendedMessageBoxButtons.OK,
                ExtendedKryptonMessageBoxIcon.Custom,
                defaultButton: KryptonMessageBoxDefaultButton.Button1,
                options: (MessageBoxOptions)0,
                displayHelpButton: false,
                showCtrlCopy: null,
                messageBoxTypeface: typeface,
                customImageIcon: _underConstruction,
                applicationPath: null,
                messageContainerType: ExtendedKryptonMessageBoxMessageContainerType.Normal,
                linkLabelCommand: null,
                contentLinkArea: null,
                linkLaunchArgument: null,
                openInExplorer: null,
                messageTextAlignment: ContentAlignment.MiddleLeft,
                richTextBoxTextAlignment: null,
                showOptionalCheckBox: null,
                optionalCheckBoxChecked: null,
                optionalCheckBoxText: null,
                useOptionalCheckBoxThreeState: null,
                useTimeOut: false,
                timeOut: 60,
                timerResult: DialogResult.None);
        }
    }
}