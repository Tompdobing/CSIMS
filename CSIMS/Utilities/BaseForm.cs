using CSIMS.BusinessLogic.SettingsManager;
using Krypton.Toolkit;
using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace CSIMS.Utilities
{
    public class BaseForm : KryptonForm
    {
        public BaseForm()
        {
            // Do not call InitializeComponent here
            this.PaletteMode = PaletteMode.Custom;
            this.Palette = PaletteManager.Instance.GlobalPalette;
            this.DoubleBuffered = true;
            this.Paint += BaseForm_Paint; // Subscribe to Paint event
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            //InitializeComponent();
            //PaletteManager.Instance.ApplyPaletteToControls(this);
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            // 
            // BaseForm
            // 
            this.ClientSize = new System.Drawing.Size(284, 261);
            this.Name = "BaseForm";
            this.Load += new System.EventHandler(this.BaseForm_Load);
            this.ResumeLayout(false);

        }

        protected void CalculateAndSetAge(DateTime dateOfBirth, KryptonTextBox ageTextBox)
        {
            if (ageTextBox == null)
            {
                // Handle the case where the TextBox is not provided (optional but good practice)
                return;
            }

            DateTime now = DateTime.Now;

            int years = now.Year - dateOfBirth.Year;
            int months = now.Month - dateOfBirth.Month;

            // Adjust years and months if the current month is before the birth month
            if (months < 0)
            {
                years--;
                months += 12;
            }

            // Ensure years and months are not negative (can happen with future dates)
            if (years < 0) years = 0;
            if (months < 0) months = 0; // Should not happen after the above adjustment, but for safety

            ageTextBox.Text = $"{years} Years {months} Months";
        }

        private void BaseForm_Load(object sender, EventArgs e)
        {

        }

        /// <summary>
        /// Draws the palette background for all derived forms.
        /// Derived forms should not override the Paint event unless custom drawing is required.
        /// </summary>
        protected virtual void BaseForm_Paint(object sender, PaintEventArgs e)
        {
           PaletteManager.Instance.DrawFormBackground(e.Graphics, this.ClientRectangle);
        }
    }
}