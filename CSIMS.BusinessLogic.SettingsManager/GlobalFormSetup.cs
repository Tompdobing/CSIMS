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
            myForm.FormBorderStyle = FormBorderStyle.FixedSingle;
            myForm.StartPosition = FormStartPosition.CenterScreen;
            myForm.AutoScaleMode = AutoScaleMode.Dpi;
            myForm.FormTitleAlign = PaletteRelativeAlign.Center;
            SetFormPosition(myForm);

        }

        /// <summary>
        /// Sets the text of the specified <see cref="KryptonForm"/> to include the product name, version, and an optional form-specific text.
        /// </summary>
        /// <param name="form">The <see cref="KryptonForm"/> whose text will be set.</param>
        /// <param name="FormText">Optional. The specific text to append to the form's title. Defaults to an empty string.</param>
        /// <param name="Version">Optional. The version string to include in the form's title. Defaults to an empty string. (Currently unused.)</param>
        public void DynamicFormSettings(KryptonForm form, string FormText = "", string Version = "")
        {
            form.Text = "Crystal: SIMs : " + GetVersionProduct() + " Version " + FormText;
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


        private string GetVersionProduct()
        {
            return "Winter";
        }
    }
}
