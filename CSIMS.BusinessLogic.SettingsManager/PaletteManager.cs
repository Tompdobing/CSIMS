using Krypton.Toolkit;
using Krypton.Toolkit.Suite.Extended.Drawing;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace CSIMS.BusinessLogic.SettingsManager
{
    /// <summary>
    /// Manages the global palette settings for the application.
    /// </summary>
    public sealed class PaletteManager
    {
        // Centralized color definitions
        private static readonly Color PrimaryButtonColor = Color.Black;
        private static readonly Color ButtonBorderColor = Color.DarkBlue;
        private static readonly Color ButtonHoverColor = Color.RoyalBlue;
        private static readonly Color ButtonDefaultColor = Color.SteelBlue;
        private static readonly Color ButtonDefaultColor2 = Color.LightSteelBlue;
        private static readonly Color PrimaryFormBorderColor = Color.AliceBlue;
        private static readonly Color TextBoxBorderColor = Color.LightGray;
        private static readonly Color TextBoxBackColor = Color.White;
        private static readonly Color TextBoxDisabledBackColor = Color.LightGray;
        private static readonly Color LabelTextColor = Color.Green;
        private static readonly Color HeaderBackColor = Color.SteelBlue;
        private static readonly Color HeaderBackColor2 = Color.LightSteelBlue;
        private static readonly Color BackColour = Color.LightSteelBlue;
        private static readonly Color FBortom = Color.SteelBlue;
        private static readonly Color GridHeaderBorderColor = Color.DarkBlue;
        private static readonly Color GridHeaderBackColor = Color.SteelBlue;
        private static readonly Color GridHeaderBackColor2 = Color.LightSteelBlue;

        // Centralized font definitions
        private static readonly Font LabelFont = new Font("Segoe UI", 10F, FontStyle.Regular);
        private static readonly Font TextBoxFont = new Font("Segoe UI", 10F, FontStyle.Regular);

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

            GlobalManager.GlobalCustomPalette = GlobalPalette;



            InitializeFormStyles();
            InitializeButtonStyles();
            InitializeTextBoxStyles();
            InitializeLabelStyles();
            InitializeHeaderStyles();
            InitializeComboBoxStyles();
            InitializeGridStyles();
            InitializePanelStyles();
            InitializeDateTimePickerStyles(); // <-- Add this line
            InitializeGeneralStyles();

        }

        /// <summary>
        /// Initializes the form styles for the global palette.
        /// </summary>
        private void InitializeFormStyles()
        {
            GlobalPalette.FormStyles.FormMain.StateCommon.Back.Color1 = PrimaryFormBorderColor;
            GlobalPalette.FormStyles.FormMain.StateCommon.Back.Color2 = TextBoxBackColor;
        }

        /// <summary>
        /// Initializes the button styles for the global palette.
        /// </summary>
        private void InitializeButtonStyles()
        {
            var buttonCommon = GlobalPalette.ButtonStyles.ButtonCommon;
            buttonCommon.OverrideDefault.Back.Color1 = ButtonDefaultColor;
            buttonCommon.OverrideDefault.Back.Color2 = ButtonDefaultColor2;
            buttonCommon.OverrideDefault.Border.Color1 = ButtonBorderColor;
            buttonCommon.OverrideDefault.Border.Color2 = ButtonBorderColor;
            buttonCommon.StateNormal.Back.Color1 = PrimaryButtonColor;
            buttonCommon.StateNormal.Back.Color2 = PrimaryButtonColor;
            buttonCommon.StateNormal.Border.Color1 = ButtonBorderColor;
            buttonCommon.StateNormal.Border.Color2 = ButtonBorderColor;
            buttonCommon.StateNormal.Content.ShortText.Color1 = Color.White;
            buttonCommon.StateTracking.Back.Color1 = ButtonHoverColor;
            buttonCommon.StateTracking.Back.Color2 = ButtonDefaultColor2;
            buttonCommon.StateTracking.Border.Color1 = Color.Navy;
            buttonCommon.StateTracking.Content.ShortText.Color1 = Color.White;
            buttonCommon.StateCommon.Content.Padding = new Padding(5);
           // buttonCommon.StateCommon.Content.ShortText.Font = new Font("Segoe UI", 12F, FontStyle.Regular);
        }

        /// <summary>
        /// Initializes the text box styles for the global palette.
        /// </summary>
        private void InitializeTextBoxStyles()
        {
            var inputCommon = GlobalPalette.InputControlStyles.InputControlCommon;
            // Common State
            inputCommon.StateCommon.Back.Color1 = TextBoxBackColor;
            inputCommon.StateCommon.Back.Color2 = TextBoxBackColor;
            inputCommon.StateCommon.Border.Color1 = TextBoxBorderColor;
            inputCommon.StateCommon.Border.Color2 = TextBoxBorderColor;
            inputCommon.StateCommon.Content.ShortText.Color1 = Color.Black;
            inputCommon.StateCommon.Content.Padding = new Padding(3);
            inputCommon.StateCommon.Border.Rounding = 3;
            inputCommon.StateCommon.Content.ShortText.Font = TextBoxFont;
            inputCommon.StateCommon.Border.DrawBorders = PaletteDrawBorders.All;
            inputCommon.StateCommon.Border.Width= 1;
            // Normal State
            inputCommon.StateNormal.Back.Color1 = TextBoxBackColor;
            inputCommon.StateNormal.Back.Color2 = TextBoxBackColor;
            inputCommon.StateNormal.Border.Color1 = TextBoxBorderColor;
            inputCommon.StateNormal.Border.Color2 = TextBoxBorderColor;
            inputCommon.StateNormal.Content.ShortText.Color1 = Color.Black;
            // Active State
            inputCommon.StateActive.Back.Color1 = TextBoxBackColor;
            inputCommon.StateActive.Back.Color2 = TextBoxBackColor;
            inputCommon.StateActive.Border.Color1 = ButtonBorderColor;
            inputCommon.StateActive.Border.Color2 = ButtonBorderColor;
            inputCommon.StateActive.Content.ShortText.Color1 = Color.Black;
            // Disabled State
            inputCommon.StateDisabled.Back.Color1 = TextBoxDisabledBackColor;
            inputCommon.StateDisabled.Border.Color1 = Color.Gray;
            inputCommon.StateDisabled.Content.ShortText.Color1 = Color.DarkGray;
        }

        /// <summary>
        /// Initializes the label styles for the global palette.
        /// </summary>
        private void InitializeLabelStyles()
        {
            var labelNormal = GlobalPalette.LabelStyles.LabelNormalControl;
            labelNormal.StateCommon.ShortText.Color1 = LabelTextColor;
            labelNormal.StateCommon.ShortText.Font = LabelFont;
        }

        /// <summary>
        /// Initializes the header styles for the global palette.
        /// </summary>
        private void InitializeHeaderStyles()
        {
            var headerPrimary = GlobalPalette.HeaderStyles.HeaderPrimary;
            headerPrimary.StateCommon.Back.Color1 = HeaderBackColor;
            headerPrimary.StateCommon.Back.Color2 = HeaderBackColor2;
            headerPrimary.StateCommon.Content.ShortText.Color1 = Color.White;
        }
        /// <summary>
        /// Initializes the DateTimePicker styles for the global palette.
        /// </summary>
        private void InitializeDateTimePickerStyles()
        {
            var dtpCommon = GlobalPalette.InputControlStyles.InputControlStandalone;
            // Common State
            dtpCommon.StateCommon.Back.Color1 = TextBoxBackColor;
            dtpCommon.StateCommon.Back.Color2 = TextBoxBackColor;
            dtpCommon.StateCommon.Border.Color1 = TextBoxBorderColor;
            dtpCommon.StateCommon.Border.Color2 = TextBoxBorderColor;
            dtpCommon.StateCommon.Border.Rounding = 3;
            dtpCommon.StateCommon.Border.DrawBorders = PaletteDrawBorders.All;
            dtpCommon.StateCommon.Border.Width = 1;
            dtpCommon.StateCommon.Content.ShortText.Color1 = Color.Black;
            dtpCommon.StateCommon.Content.ShortText.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            dtpCommon.StateCommon.Content.Padding = new Padding(3);
            
            
            // Normal State
            dtpCommon.StateNormal.Back.Color1 = TextBoxBackColor;
            dtpCommon.StateNormal.Border.Color1 = TextBoxBorderColor;
            dtpCommon.StateNormal.Content.ShortText.Color1 = Color.Black;

            // Active State
            dtpCommon.StateActive.Back.Color1 = TextBoxBackColor;
            dtpCommon.StateActive.Border.Color1 = ButtonBorderColor;
            dtpCommon.StateActive.Content.ShortText.Color1 = Color.Black;

            // Disabled State
            dtpCommon.StateDisabled.Back.Color1 = TextBoxDisabledBackColor;
            dtpCommon.StateDisabled.Border.Color1 = Color.Gray;
            dtpCommon.StateDisabled.Content.ShortText.Color1 = Color.DarkGray;
        }
        /// <summary>
        /// Initializes the combo box styles for the global palette.
        /// </summary>
        private void InitializeComboBoxStyles()
        {
            var comboCommon = GlobalPalette.InputControlStyles.InputControlCommon;
            // Common State
            comboCommon.StateCommon.Back.Color1 = TextBoxBackColor;
            
            comboCommon.StateCommon.Border.Color1 = Color.Black;
            comboCommon.StateCommon.Border.Color2 = Color.Black;
            comboCommon.StateCommon.Border.Rounding = 3;
            comboCommon.StateCommon.Content.ShortText.Color1 = Color.Black;
            comboCommon.StateCommon.Content.ShortText.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            comboCommon.StateCommon.Border.DrawBorders = PaletteDrawBorders.All;
            //omboCommon.StateCommon.DropBack.Color1 = Color.SteelBlue;
            comboCommon.StateCommon.Border.Width = 1;
            

            // Normal State
            comboCommon.StateNormal.Back.Color1 = TextBoxBackColor;
            comboCommon.StateNormal.Border.Color1 = TextBoxBorderColor;
            comboCommon.StateNormal.Content.ShortText.Color1 = Color.Black;
            comboCommon.StateNormal.Content.Padding = new Padding(3);
            // Active (Focused) State
            comboCommon.StateActive.Back.Color1 = TextBoxBackColor;
            comboCommon.StateActive.Border.Color1 = ButtonBorderColor;
            comboCommon.StateActive.Content.ShortText.Color1 = Color.Black;
            // Disabled State
            comboCommon.StateDisabled.Back.Color1 = TextBoxDisabledBackColor;
            comboCommon.StateDisabled.Border.Color1 = Color.Gray;
            comboCommon.StateDisabled.Content.ShortText.Color1 = Color.DarkGray;
        }

        /// <summary>
        /// Initializes the grid styles for the global palette.
        /// </summary>
        private void InitializeGridStyles()
        {
            var gridCommon = GlobalPalette.GridStyles.GridCommon;
            gridCommon.StateCommon.Background.Color1 = TextBoxBackColor;
            gridCommon.StateCommon.Background.Color2 = TextBoxBackColor;
            gridCommon.StateCommon.DataCell.Back.Color1 = TextBoxBackColor;
            gridCommon.StateCommon.DataCell.Back.Color2 = TextBoxBackColor;
            gridCommon.StateCommon.DataCell.Border.Color1 = TextBoxBorderColor;
            gridCommon.StateCommon.DataCell.Border.Color2 = TextBoxBorderColor;
            gridCommon.StateCommon.DataCell.Content.Color1 = Color.Black;
            gridCommon.StateCommon.HeaderColumn.Back.Color1 = GridHeaderBackColor;
            gridCommon.StateCommon.HeaderColumn.Back.Color2 = GridHeaderBackColor2;
            gridCommon.StateCommon.HeaderColumn.Border.Color1 = GridHeaderBorderColor;
            gridCommon.StateCommon.HeaderColumn.Border.Color2 = GridHeaderBorderColor;
            gridCommon.StateCommon.HeaderColumn.Content.Color1 = Color.White;
        }

        /// <summary>
        /// Initializes the panel styles for the global palette.
        /// </summary>
        private void InitializePanelStyles()
        {
            var panelCommon = GlobalPalette.PanelStyles.PanelCommon;
            //panelCommon.StateCommon.Color1 = SystemColors.Control;
           // panelCommon.StateCommon.Color2 = SystemColors.Control;
        }

        /// <summary>
        /// Initializes general styles for the global palette.
        /// </summary>
        private void InitializeGeneralStyles()
        {
            GlobalPalette.Common.StateCommon.Border.Rounding = 10;
        }

        /// <summary>
        /// Gets the singleton instance of the <see cref="PaletteManager"/> class.
        /// </summary>
        public static PaletteManager Instance => _instance;

        /// <summary>
        /// Applies the global palette to all controls within the specified parent control.
        /// </summary>
        /// <param name="parent">The parent control to which the palette will be applied.</param>
        public void ApplyPaletteToControls(Control parent)
        {
            // Use a stack to avoid deep recursion
            var stack = new Stack<Control>();
            stack.Push(parent);

            while (stack.Count > 0)
            {
                var control = stack.Pop();

                if (control is KryptonTextBox textBox)
                {
                    if (textBox.PaletteMode == PaletteMode.Global)
                    {
                        textBox.InputControlStyle = InputControlStyle.Standalone;
                        textBox.PaletteMode = PaletteMode.Custom;
                        textBox.PaletteMode = PaletteMode.Global;
                    }
                }
                else if (control is KryptonComboBox cmb)
                {
                    if (cmb.PaletteMode == PaletteMode.Global)
                    {
                        cmb.InputControlStyle = InputControlStyle.Custom1;
                        //cmb.PaletteMode = PaletteMode.Custom;
                        cmb.PaletteMode = PaletteMode.Global;
                        cmb.StateCommon.DropBack.Color1 = Color.SteelBlue;
                        //cmb.StateCommon.DropBack.Color1 = System.Drawing.Color.AliceBlue;
                        cmb.StateCommon.DropBack.Color2 = System.Drawing.Color.LightSteelBlue;
                        cmb.StateCommon.ComboBox.Border.DrawBorders = PaletteDrawBorders.All;
                        //cmb.StateCommon.ComboBox.Content.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular);
                        cmb.AlwaysActive = true;
                    }
                }
                else if (control is KryptonTableLayoutPanel ktlp)
                {
                    if (ktlp.Palette == GlobalPalette)
                    {
                        ktlp.PaletteMode = PaletteMode.Custom;
                        ktlp.Palette = GlobalPalette;
                    }
                }

                // Add child controls to the stack
                foreach (Control child in control.Controls)
                {
                    stack.Push(child);
                }
            }
        }

        /// <summary>
        /// Allows changing the palette mode at runtime (e.g., for theme switching).
        /// </summary>
        /// <param name="mode">The new palette mode.</param>
        public void ApplyTheme(PaletteMode mode)
        {
            GlobalPalette.BaseRenderMode = RendererMode.Custom;
            // Optionally, re-apply color settings here if needed
        }

        /// <summary>
        /// Draws a gradient background for a form using palette colors.
        /// </summary>
        /// <param name="graphics">The graphics object to draw on.</param>
        /// <param name="rect">The rectangle area to fill.</param>
        public void DrawFormBackground(Graphics graphics, Rectangle rect)
        {
            using (LinearGradientBrush brush = new LinearGradientBrush(
                rect,
                BackColour,
                FBortom,
                90F))
            {
                graphics.FillRectangle(brush, rect);
            }
        }
    }
}