using CSIMS.BusinessLogic.SettingsManager;
using CSIMS.BusinessLogic.Validator;
using CSIMS.Properties;
using CSIMS.Utilities;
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
    public partial class TestBuildForm : BaseForm
    {
        
        public TestBuildForm()
        {
            InitializeComponent();
            
        }
        /// <summary>
        /// This method is called when the form is loaded.
        /// Currently, no specific actions are required during the load event.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The event data.</param>
        private void TestBuildForm_Load(object sender, EventArgs e)
        {
            // Intentionally left empty as no initialization logic is required at this time.
        }

        private void AdmiAddrdgv_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
