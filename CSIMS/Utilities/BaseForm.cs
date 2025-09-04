using CSIMS.BusinessLogic.SettingsManager;
using Krypton.Toolkit;
using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace CSIMS.Utilities
{
    public class BaseForm : KryptonForm
    {
        private static bool IsDesignModeStatic =>
            LicenseManager.UsageMode == LicenseUsageMode.Designtime ||
            (Process.GetCurrentProcess()?.ProcessName?.Equals("devenv", StringComparison.OrdinalIgnoreCase) ?? false);

        protected bool IsDesignMode =>
            IsDesignModeStatic || (Site?.DesignMode ?? false) || DesignMode;

        public BaseForm()
        {
            // Do not call InitializeComponent here
            this.PaletteMode = PaletteMode.Global;
            this.DoubleBuffered = true;

            // Avoid palette/graphics calls in the designer
            if (!IsDesignModeStatic)
            {
                this.Paint += BaseForm_Paint; // Subscribe to Paint event at runtime only
            }
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            // Skip palette application in the designer to avoid service initialization issues
            if (!IsDesignMode)
            {
                PaletteManager.Instance.ApplyPaletteToControls(this);
            }
            AutoScaleMode = AutoScaleMode.None;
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
                return;
            }

            DateTime now = DateTime.Now;

            int years = now.Year - dateOfBirth.Year;
            int months = now.Month - dateOfBirth.Month;

            if (months < 0)
            {
                years--;
                months += 12;
            }

            if (years < 0) years = 0;
            if (months < 0) months = 0;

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
            if (IsDesignMode || e?.Graphics == null || this.ClientRectangle.Width <= 0 || this.ClientRectangle.Height <= 0)
            {
                return;
            }

            PaletteManager.Instance.DrawFormBackground(e.Graphics, this.ClientRectangle);
        }
    }
}