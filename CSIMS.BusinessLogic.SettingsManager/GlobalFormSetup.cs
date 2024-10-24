using Krypton.Toolkit;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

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
            myForm.AutoScaleMode = AutoScaleMode.None;
            myForm.FormTitleAlign = PaletteRelativeAlign.Center;
            myForm.PaletteMode = PaletteMode.Microsoft365Black;
            //show scroll bars on form 
            myForm.AutoScroll = true;
            SetFormPosition(myForm);
            //myForm.ShowScrollbars = true;
            SetTextBoxBackColor(myForm);

        }

        public void DynamicFormSettings(KryptonForm form, string FormText = "", string Version = "")
        {
            form.Text = "Crystal: Student Information Management: " + FormText;
        }

        // write a method will set the back color of all textboxes on a form to light gray
        public void SetTextBoxBackColor(KryptonForm form)
        {
            foreach (Control c in form.Controls.OfType<KryptonTextBox>())
            {
                c.BackColor = Color.LightGray;

            }
            foreach (KryptonLabel label in form.Controls.OfType<KryptonLabel>())
            {
                //label.StateCommon.ShortText.Font = new Font("Trebuchet MS", label.StateCommon.ShortText.Font.Size, FontStyle.Italic);
                label.StateCommon.ShortText.Font = new Font("Trebuchet MS", 12, FontStyle.Bold);
            }

        }

        /// <summary>
        /// Sets the position of the form to the center of the primary screen.
        /// </summary>
        /// <param name="KForm">The form to be positioned.</param>
        private void SetFormPosition(KryptonForm KForm)
        {
            // Set the start position to manual
            KForm.StartPosition = FormStartPosition.Manual;

            // Get the primary screen's working area
            Rectangle primaryScreenBounds = Screen.PrimaryScreen.WorkingArea;

            // Center the form on the primary screen
            KForm.Location = new Point(
                primaryScreenBounds.X + (primaryScreenBounds.Width - KForm.Width) / 2,
                primaryScreenBounds.Y + (primaryScreenBounds.Height - KForm.Height) / 2);
        }
    }
}
