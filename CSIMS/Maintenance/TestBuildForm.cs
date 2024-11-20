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
    public partial class TestBuildForm : Form
    {
        public TestBuildForm()
        {
            InitializeComponent();
        }

        private void TestBuildForm_Load(object sender, EventArgs e)
        {
            ExecuteFormLoad();
        }
        private void ExecuteFormLoad()
        {
           
            kryptonTextBox1.TextBox.BorderStyle = BorderStyle.FixedSingle; // Corrected line
        }
    }
}
