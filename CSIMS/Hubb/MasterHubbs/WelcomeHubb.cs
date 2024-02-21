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
using CSIMS.BusinessLogic.SettingsManager;
using CSIMS.Properties;
using System.Resources;
namespace CSIMS
{
    public partial class WelcomeHubb : KryptonForm
    {
        #region Declarations
        private static GlobalFormSetup GlobalFormSetup = new GlobalFormSetup();
        private static localFormSetup localFormSetup = new localFormSetup();
        #endregion
        public WelcomeHubb()
        {
            InitializeComponent();
            FormSetup();
            
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void FormSetup()
        {
            GlobalFormSetup.StaticFormSettings(this);
            GlobalFormSetup.DynamicFormSettings(this, "Welcome Hubb");
            localFormSetup.SetFormIcon(this);
        }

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
    }
}
