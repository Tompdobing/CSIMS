using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Resources;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Krypton.Toolkit;

namespace CSIMS.BusinessLogic.SettingsManager
{
    public class GlobalFormSetup
    {
        public void StaticFormSettings(KryptonForm myForm)
        {
            myForm.MaximizeBox = false;
            myForm.MinimizeBox = false;
            myForm.BackColor = Color.LightGray;
            myForm.FormBorderStyle = FormBorderStyle.FixedSingle;
            myForm.StartPosition = FormStartPosition.CenterScreen;
            myForm.FormTitleAlign = PaletteRelativeAlign.Center;
            myForm.PaletteMode = PaletteMode.Microsoft365Black;
            //show scroll bars on form 
            myForm.AutoScroll = true;
            //myForm.ShowScrollbars = true;
            
        }

        public void DynamicFormSettings(KryptonForm form, string FormText = "", string Version = "")
        {
            form.Text = "Crystal: Student Information Management: " + FormText;
        }

        // write a method will set the back color of all textboxes on a form to light gray
        public void SetTextBoxBackColor(KryptonForm form)
        {
            foreach (Control c in form.Controls.OfType<TextBox>())
            {
                c.BackColor = Color.LightGray;
            }
        }

    }
}
