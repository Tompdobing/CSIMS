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
    /// <summary>  
    /// Provides global settings for forms in the application.  
    /// </summary>  
    public class GlobalFormSetup
    {
        /// <summary>  
        /// Applies static settings to the specified form.  
        /// </summary>  
        /// <param name="myForm">The form to apply settings to.</param>  
        public void StaticFormSettings(KryptonForm myForm)
        {
            myForm.MaximizeBox = false;
            myForm.MinimizeBox = false;
            myForm.BackColor = Color.LightGray;
            myForm.FormBorderStyle = FormBorderStyle.FixedSingle;
            myForm.StartPosition = FormStartPosition.CenterScreen;
            myForm.FormTitleAlign = PaletteRelativeAlign.Center;
            myForm.PaletteMode = PaletteMode.Microsoft365Black;
            myForm.AutoScroll = true;
        }

        /// <summary>  
        /// Applies dynamic settings to the specified form.  
        /// </summary>  
        /// <param name="form">The form to apply settings to.</param>  
        /// <param name="FormText">The text to display in the form's title bar.</param>  
        /// <param name="Version">The version information to display in the form's title bar.</param>  
        public void DynamicFormSettings(KryptonForm form, string FormText = "", string Version = "")
        {
            form.Text = "Crystal: Student Information Management: " + FormText;
        }

        /// <summary>  
        /// Sets the background color of all textboxes on the specified form to light gray.  
        /// </summary>  
        /// <param name="form">The form containing the textboxes.</param>  
        public void SetTextBoxBackColor(KryptonForm form)
        {
            foreach (Control c in form.Controls.OfType<TextBox>())
            {
                c.BackColor = Color.LightGray;
            }
        }
    }
}
