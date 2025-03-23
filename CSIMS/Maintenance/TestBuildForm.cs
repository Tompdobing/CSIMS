using CSIMS.BusinessLogic.SettingsManager;
using CSIMS.BusinessLogic.Validator;
using CSIMS.Properties;
using Krypton.Toolkit;
using Krypton.Toolkit.Suite.Extended.Dialogs;
using Krypton.Toolkit.Suite.Extended.Settings.Classes;
using Krypton.Toolkit.Suite.Extended.Specialised.Dialogs;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CSIMS.Maintenance
{
    public partial class TestBuildForm : KryptonForm
    {
        
        public TestBuildForm()
        {
            InitializeComponent();
            this.Palette = PaletteManager.Instance.GlobalPalette;
            this.PaletteMode = PaletteMode.Custom;
        }
        /// <summary>
        /// This method is called when the form is loaded   
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void TestBuildForm_Load(object sender, EventArgs e)
        {
            ExecuteFormLoad();
            //string userName = KryptonInputBox.Show("Enter your name", "Name", "John Doe");
            
            



            //KryptonSplashDialog splashDialog = new KryptonSplashDialog(true, @"Extended Toolkit Test App", Resources.production);
            //splashDialog.ShowDialog();
        }
        /// <summary>
        /// This method is called when the form is loaded
        /// </summary>
        private void ExecuteFormLoad()
        {
            //SpecialisedDialogBooleanSettingsManager settingsManager = new SpecialisedDialogBooleanSettingsManager();
            //settingsManager.LoadSettings();

            //Exception sampleException = new Exception("Sample Exception");
            //KryptonExceptionCaptureDialog kryptonExceptionCaptureDialog = new KryptonExceptionCaptureDialog(sampleException, "Error", true, false);
            //kryptonExceptionCaptureDialog.Font = new Font("Segoe UI", 25, FontStyle.Bold);
            //kryptonExceptionCaptureDialog.ShowDialog();
        }

        private void PopulateRandomData()
        {

        }

        private void kryptonButton1_Click(object sender, EventArgs e)
        {

        }

        private void kryptonButton2_Click(object sender, EventArgs e)
        {

        }
    }
}
