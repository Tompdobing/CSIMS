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
        /// <summary>
        /// This method is called when the form is loaded   
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void TestBuildForm_Load(object sender, EventArgs e)
        {
            ExecuteFormLoad();
        }
        /// <summary>
        /// This method is called when the form is loaded
        /// </summary>
        private void ExecuteFormLoad()
        {
            // Customize the appearance of the textbox using Krypton Toolkit
            //kryptonTextBox1.StateCommon.Border.Color1 = Color.Gray;
            //kryptonTextBox1.StateCommon.Border.Color2 = Color.Gray;
            //kryptonTextBox1.StateCommon.Border.DrawBorders = Krypton.Toolkit.PaletteDrawBorders.All;
            //kryptonTextBox1.StateCommon.Border.Rounding = 5;
            //kryptonTextBox1.StateCommon.Content.Font = new Font("Arial", 12, FontStyle.Regular);
            //kryptonTextBox1.StateCommon.Content.Color1 = Color.Black;
            //kryptonTextBox1.StateCommon.Back.Color1 = Color.White;
            ////kryptonTextBox1.StateCommon.Back.GetBackColor2 = Color.White;
        }








    }
}
