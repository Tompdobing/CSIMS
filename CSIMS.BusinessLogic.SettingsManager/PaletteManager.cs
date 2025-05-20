using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Krypton.Toolkit;
using System.Drawing;
using Krypton.Toolkit.Suite.Extended.Drawing;
using System.Windows.Forms;


namespace CSIMS.BusinessLogic.SettingsManager
{
    /// <summary>
    /// Manages the global palette settings for the application.
    /// </summary>
    public sealed class PaletteManager
    {
        private static readonly PaletteManager _instance = new PaletteManager();

        /// <summary>
        /// Gets the global palette used by the application.
        /// </summary>
        public KryptonCustomPaletteBase GlobalPalette { get; private set; }

        /// <summary>
        /// Gets the global manager used by the application.
        /// </summary>
        public KryptonManager GlobalManager { get; private set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="PaletteManager"/> class.
        /// </summary>
        private PaletteManager()
        {
            GlobalPalette = new KryptonCustomPaletteBase();
            GlobalManager = new KryptonManager();
            GlobalManager.GlobalPalette = GlobalPalette;

            // Base Palette Mode
            GlobalPalette.BasePaletteMode = PaletteMode.Custom;
            //Disabled for now to avoid breaking the application
            //GlobalPalette.BasePaletteMode = PaletteMode.Microsoft365Black;

            // ---------------- Form Styling ----------------
            GlobalPalette.FormStyles.FormMain.StateCommon.Back.Color1 = Color.Green;
            GlobalPalette.FormStyles.FormMain.StateCommon.Back.Color2 = Color.White;

            // ---------------- Button Styling ----------------
            GlobalPalette.ButtonStyles.ButtonCommon.OverrideDefault.Back.Color1 = Color.SteelBlue;
            GlobalPalette.ButtonStyles.ButtonCommon.OverrideDefault.Back.Color2 = Color.LightSteelBlue;
            GlobalPalette.ButtonStyles.ButtonCommon.OverrideDefault.Border.Color1 = Color.DarkBlue;
            GlobalPalette.ButtonStyles.ButtonCommon.OverrideDefault.Border.Color2 = Color.DarkBlue;
            GlobalPalette.ButtonStyles.ButtonCommon.StateNormal.Back.Color1 = Color.SteelBlue;
            GlobalPalette.ButtonStyles.ButtonCommon.StateNormal.Back.Color2 = Color.LightSteelBlue;
            GlobalPalette.ButtonStyles.ButtonCommon.StateNormal.Border.Color1 = Color.DarkBlue;
            GlobalPalette.ButtonStyles.ButtonCommon.StateNormal.Border.Color2 = Color.DarkBlue;
            GlobalPalette.ButtonStyles.ButtonCommon.StateNormal.Content.ShortText.Color1 = Color.White;
            GlobalPalette.ButtonStyles.ButtonCommon.StateTracking.Back.Color1 = Color.RoyalBlue;
            GlobalPalette.ButtonStyles.ButtonCommon.StateTracking.Back.Color2 = Color.LightSteelBlue;
            GlobalPalette.ButtonStyles.ButtonCommon.StateTracking.Border.Color1 = Color.Navy;
            GlobalPalette.ButtonStyles.ButtonCommon.StateTracking.Content.ShortText.Color1 = Color.White;

            // ---------------- TextBox Styling ----------------
            // Common State
            GlobalPalette.InputControlStyles.InputControlCommon.StateCommon.Back.Color1 = Color.White;
            GlobalPalette.InputControlStyles.InputControlCommon.StateCommon.Back.Color2 = Color.White;
            GlobalPalette.InputControlStyles.InputControlCommon.StateCommon.Border.Color1 = Color.SteelBlue;
            GlobalPalette.InputControlStyles.InputControlCommon.StateCommon.Border.Color2 = Color.SteelBlue;
            GlobalPalette.InputControlStyles.InputControlCommon.StateCommon.Content.ShortText.Color1 = Color.Black;
            GlobalPalette.InputControlStyles.InputControlCommon.StateCommon.Border.Rounding = 5;

            // Normal State
            GlobalPalette.InputControlStyles.InputControlCommon.StateNormal.Back.Color1 = Color.White;
            GlobalPalette.InputControlStyles.InputControlCommon.StateNormal.Back.Color2 = Color.White;
            GlobalPalette.InputControlStyles.InputControlCommon.StateNormal.Border.Color1 = Color.SteelBlue;
            GlobalPalette.InputControlStyles.InputControlCommon.StateNormal.Border.Color2 = Color.SteelBlue;
            GlobalPalette.InputControlStyles.InputControlCommon.StateNormal.Content.ShortText.Color1 = Color.Black;

            // Active State
            GlobalPalette.InputControlStyles.InputControlCommon.StateActive.Back.Color1 = Color.White;
            GlobalPalette.InputControlStyles.InputControlCommon.StateActive.Back.Color2 = Color.White;
            GlobalPalette.InputControlStyles.InputControlCommon.StateActive.Border.Color1 = Color.DarkBlue;
            GlobalPalette.InputControlStyles.InputControlCommon.StateActive.Border.Color2 = Color.DarkBlue;
            GlobalPalette.InputControlStyles.InputControlCommon.StateActive.Content.ShortText.Color1 = Color.Black;

            // Disabled State
            GlobalPalette.InputControlStyles.InputControlCommon.StateDisabled.Back.Color1 = Color.LightGray;
            GlobalPalette.InputControlStyles.InputControlCommon.StateDisabled.Border.Color1 = Color.Gray;
            GlobalPalette.InputControlStyles.InputControlCommon.StateDisabled.Content.ShortText.Color1 = Color.DarkGray;

            // ---------------- Label Styling ----------------
            GlobalPalette.LabelStyles.LabelNormalControl.StateCommon.ShortText.Color1 = Color.DarkSlateGray;

            // ---------------- Header Styling ----------------
            GlobalPalette.HeaderStyles.HeaderPrimary.StateCommon.Back.Color1 = Color.SteelBlue;
            GlobalPalette.HeaderStyles.HeaderPrimary.StateCommon.Back.Color2 = Color.LightSteelBlue;
            GlobalPalette.HeaderStyles.HeaderPrimary.StateCommon.Content.ShortText.Color1 = Color.White;

            // ---------------- ComboBox Styling ----------------
            // Common State
            GlobalPalette.InputControlStyles.InputControlCustom1.StateCommon.Back.Color1 = Color.White;
            GlobalPalette.InputControlStyles.InputControlCustom1.StateCommon.Border.Color1 = Color.SteelBlue;
            GlobalPalette.InputControlStyles.InputControlCustom1.StateCommon.Border.Color2 = Color.SteelBlue;
            GlobalPalette.InputControlStyles.InputControlCustom1.StateCommon.Border.Rounding = 5;
            GlobalPalette.InputControlStyles.InputControlCustom1.StateCommon.Content.ShortText.Color1 = Color.Black;

            // Normal State
            GlobalPalette.InputControlStyles.InputControlCustom1.StateNormal.Back.Color1 = Color.White;
            GlobalPalette.InputControlStyles.InputControlCustom1.StateNormal.Border.Color1 = Color.SteelBlue;
            GlobalPalette.InputControlStyles.InputControlCustom1.StateNormal.Content.ShortText.Color1 = Color.Black;

            // Active (Focused) State
            GlobalPalette.InputControlStyles.InputControlCustom1.StateActive.Back.Color1 = Color.White;
            GlobalPalette.InputControlStyles.InputControlCustom1.StateActive.Border.Color1 = Color.DarkBlue;
            GlobalPalette.InputControlStyles.InputControlCustom1.StateActive.Content.ShortText.Color1 = Color.Black;

            // Disabled State
            GlobalPalette.InputControlStyles.InputControlCustom1.StateDisabled.Back.Color1 = Color.LightGray;
            GlobalPalette.InputControlStyles.InputControlCustom1.StateDisabled.Border.Color1 = Color.Gray;
            GlobalPalette.InputControlStyles.InputControlCustom1.StateDisabled.Content.ShortText.Color1 = Color.DarkGray;

            // GlobalPalette.InputControlStyles.InputControlCustom1.StateContextTracking.Back.Color1 = Color.Red;
            // ---------------- DataGridView Styling ----------------
            GlobalPalette.GridStyles.GridCommon.StateCommon.Background.Color1 = Color.White;
            GlobalPalette.GridStyles.GridCommon.StateCommon.Background.Color2 = Color.White;
            GlobalPalette.GridStyles.GridCommon.StateCommon.DataCell.Back.Color1 = Color.White;
            GlobalPalette.GridStyles.GridCommon.StateCommon.DataCell.Back.Color2 = Color.White;
            GlobalPalette.GridStyles.GridCommon.StateCommon.DataCell.Border.Color1 = Color.SteelBlue;
            GlobalPalette.GridStyles.GridCommon.StateCommon.DataCell.Border.Color2 = Color.SteelBlue;
            GlobalPalette.GridStyles.GridCommon.StateCommon.DataCell.Content.Color1 = Color.Black;
            GlobalPalette.GridStyles.GridCommon.StateCommon.HeaderColumn.Back.Color1 = Color.SteelBlue;
            GlobalPalette.GridStyles.GridCommon.StateCommon.HeaderColumn.Back.Color2 = Color.LightSteelBlue;
            GlobalPalette.GridStyles.GridCommon.StateCommon.HeaderColumn.Border.Color1 = Color.DarkBlue;
            GlobalPalette.GridStyles.GridCommon.StateCommon.HeaderColumn.Border.Color2 = Color.DarkBlue;
            GlobalPalette.GridStyles.GridCommon.StateCommon.HeaderColumn.Content.Color1 = Color.White;

            // ---------------- General Border Rounding ----------------
            GlobalPalette.Common.StateCommon.Border.Rounding = 10;

            // ---------------- KryptonTableLayout Styling ----------------
            GlobalPalette.PanelStyles.PanelCommon.StateCommon.Color1 = SystemColors.Control;
            GlobalPalette.PanelStyles.PanelCommon.StateCommon.Color2 = SystemColors.Control;

        }

        /// <summary>
        /// Gets the singleton instance of the <see cref="PaletteManager"/> class.
        /// </summary>
        public static PaletteManager Instance
        {
            get { return _instance; }
        }

        /// <summary>
        /// Applies the global palette to all controls within the specified parent control.
        /// </summary>
        /// <param name="parent">The parent control to which the palette will be applied.</param>
        public void ApplyPaletteToControls(Control parent)
        {
            foreach (Control control in parent.Controls)
            {
                if (control is KryptonTextBox textBox)
                {
                    textBox.InputControlStyle = InputControlStyle.Standalone;
                    textBox.PaletteMode = PaletteMode.Custom;
                    textBox.Palette = GlobalPalette;
                }
                // Recursively apply to child controls
                if (control.HasChildren)
                {
                    ApplyPaletteToControls(control);
                }
                if (control is KryptonComboBox CMB)
                {
                    CMB.InputControlStyle = InputControlStyle.Custom1;
                    CMB.PaletteMode = PaletteMode.Custom;
                    CMB.Palette = GlobalPalette;
                    CMB.StateTracking.Item.Back.Color1 = Color.Red;
                    CMB.StateTracking.Item.Border.Color1 = Color.Red;
                    CMB.StateCommon.DropBack.Color1 = Color.Red;

                    CMB.AlwaysActive = true;
                }

                if (control is KryptonTableLayoutPanel ktlp)
                {
                    ktlp.PaletteMode = PaletteMode.Custom;
                    ktlp.Palette = GlobalPalette;
                }
            }
        }
    }
}
