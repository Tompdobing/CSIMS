using CSIMS.BusinessLogic.SettingsManager;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Krypton.Toolkit;
using Microsoft.Win32;
namespace CSIMS.Maintenance
{

    public partial class MaintenanceWindow : KryptonForm
    {
        #region Declarations
        private static readonly GlobalFormSetup GlobalFormSetup = new GlobalFormSetup();
        private static readonly localFormSetup localFormSetup = new localFormSetup();
        #endregion

        public MaintenanceWindow()
        {
            InitializeComponent();
        }

        private void MaintenanceWindowcs_Load(object sender, EventArgs e)
        {

        }

        public void FormLoad()
        {
            GlobalFormSetup.StaticFormSettings(this);
            GlobalFormSetup.DynamicFormSettings(this, "CSIMS Maintenance Window: Classification: PUBLIC : Area: CSIMS.HQ - IT");
            localFormSetup.SetFormIcon(this);
            SetControlFormat();
        }

        private void SetControlFormat()
        {
         
        }
        

    }
}
