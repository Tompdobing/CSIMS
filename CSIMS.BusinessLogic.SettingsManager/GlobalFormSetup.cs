using Krypton.Toolkit;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace CSIMS.BusinessLogic.SettingsManager
{
    public class GlobalFormSetup
    {
        
        private KryptonCustomPaletteBase customPalette;
        public void StaticFormSettings(KryptonForm myForm)
        {
            myForm.MaximizeBox = false;
            myForm.MinimizeBox = false;
            myForm.BackColor = SystemColors.AppWorkspace;
            //myForm.BackColor = Color.FromArgb(255, 220, 217, 211);
            myForm.FormBorderStyle = FormBorderStyle.FixedSingle;
            myForm.StartPosition = FormStartPosition.CenterScreen;
            myForm.AutoScaleMode = AutoScaleMode.None;

            myForm.FormTitleAlign = PaletteRelativeAlign.Center;
            myForm.PaletteMode = PaletteMode.SparkleBlue;
            myForm.Palette = customPalette;
            myForm.AutoScroll = true;
            SetFormPosition(myForm);
            //myForm.ShowScrollbars = true;
            //SetTextBoxBackColor(myForm);

        }

        public void DynamicFormSettings(KryptonForm form, string FormText = "", string Version = "")
        {
            form.Text = "Crystal: SIMs : " + GetVersionProduct() + " Version " + FormText;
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

        public void CreateCustomPalette()
        {
            customPalette = new KryptonCustomPaletteBase();

            // Set custom colors for the palette
            //customPalette.BasePaletteMode = PaletteMode.ProfessionalSystem;
            //customPalette.ButtonStyles.ButtonCommon.StateCommon.Back.Color1 = Color.FromArgb(255, 128, 128);
            //customPalette.ButtonStyles.ButtonCommon.StateCommon.Back.Color2 = Color.FromArgb(255, 64, 64);
            //customPalette.ButtonStyles.ButtonCommon.StateCommon.Content.ShortText.Color1 = Color.White;
            //customPalette.ButtonStyles.ButtonCommon.StateCommon.Content.ShortText.Color2 = Color.White;

            //customPalette.FormStyles.FormMain.StateCommon.Back.Color1 = Color.FromArgb(220, 217, 211);
            //customPalette.FormStyles.FormMain.StateCommon.Back.Color2 = Color.FromArgb(220, 217, 211);

            //customPalette.HeaderStyles.HeaderForm.StateCommon.Back.Color1 = Color.FromArgb(128, 128, 255);
            //customPalette.HeaderStyles.HeaderForm.StateCommon.Back.Color2 = Color.FromArgb(64, 64, 255);
            //customPalette.HeaderStyles.HeaderForm.StateCommon.Content.ShortText.Color1 = Color.White;
            //customPalette.HeaderStyles.HeaderForm.Content.ShortText.Color2 = Color.White;

            //customPalette.PanelStyles.PanelCommon.StateCommon.Back.Color1 = Color.FromArgb(255, 255, 255);
            //customPalette.PanelStyles.PanelCommon.StateCommon.Back.Color2 = Color.FromArgb(255, 255, 255);

            // Set padding and font for KryptonTextBox
            //customPalette.InputControlStyles.InputControlCommon.StateCommon.Content.Padding = new Padding(7);
            //customPalette.InputControlStyles.InputControlCommon.StateCommon.Content.ShortText.Font = new Font("Trebuchet MS", 12, FontStyle.Regular);
        }
        public void SetTextBoxPadding(KryptonForm form)
        {
            foreach (KryptonTextBox textBox in form.Controls.OfType<KryptonTextBox>())
            {
                textBox.StateCommon.Content.Padding = new Padding(7);
            }
        }

        private string GetVersionProduct()
        {
            return "Winter";
        }
    }
}
