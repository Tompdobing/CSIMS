using CSIMS.BusinessLogic.GlobalIDManager;
using CSIMS.BusinessLogic.SettingsManager;
using CSIMS.Maintenance.Manager;
using Krypton.Toolkit;
using Krypton.Toolkit.Suite.Extended.Developer.Utilities;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CSIMS.CSIMSHQ
{
    public partial class CSIMSAppAssembly : KryptonForm
    {
        #region Declarations
        private static readonly GlobalFormSetup GlobalFormSetup = new GlobalFormSetup();
        private static readonly localFormSetup localFormSetup = new localFormSetup();
        // Removed instantiation of static class AppData
        #endregion

        public CSIMSAppAssembly()
        {
            InitializeComponent();
        }

        private void CSIMSAppData_Load(object sender, EventArgs e)
        {
            FormSetup();
        }
        private void FormSetup()
        {
            GlobalFormSetup.StaticFormSettings(this);
            GlobalFormSetup.DynamicFormSettings(this, "CSIMSHQ AppData : Classification: Confidential Restricted");
            localFormSetup.SetFormIcon(this);
            // Access static method directly from AppData class
            AppData.PopulateDataGridWithVersions(kryptonAdvancedDataGridView1);
        }
    }
}
