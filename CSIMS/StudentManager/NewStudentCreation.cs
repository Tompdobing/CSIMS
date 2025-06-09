using CSIMS.BusinessLogic.SettingsManager;
using CSIMS.Utilities;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CSIMS.StudentManager
{
    public partial class NewStudentCreation : BaseForm
    {
        #region Declarations
        private static readonly GlobalFormSetup GlobalFormSetup = new GlobalFormSetup();
        private static readonly localFormSetup localFormSetup = new localFormSetup();
        private static readonly PaletteManager PaletteManager = PaletteManager.Instance;
        #endregion
        public NewStudentCreation()
        {
            InitializeComponent();
        }

        private void NewStudentCreation_Load(object sender, EventArgs e)
        {
            FormLoad();
            PaletteManager.ApplyPaletteToControls(this);
        }

        private void FormLoad()
        {
            GlobalFormSetup.StaticFormSettings(this);
            GlobalFormSetup.DynamicFormSettings(this, "New Student Creation");
            
                }
    }
}
