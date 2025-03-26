using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Krypton.Toolkit;
using System.Drawing;


namespace CSIMS.BusinessLogic.SettingsManager
{
    public sealed class PaletteManager
    {

        private static readonly PaletteManager _instance = new PaletteManager();
        public KryptonCustomPaletteBase GlobalPalette { get; private set; }
        public KryptonManager GlobalManager { get; private set; }
        private PaletteManager()
        {
            GlobalPalette = new KryptonCustomPaletteBase();
            GlobalManager = new KryptonManager();
            GlobalManager.GlobalPalette = GlobalPalette;
            
            // Base Palette Mode
            GlobalPalette.BasePaletteMode = PaletteMode.SparkleBlue;

            // ---------------- Form Styling ----------------
            GlobalPalette.FormStyles.FormMain.StateCommon.Back.Color1 = Color.White;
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
            GlobalPalette.InputControlStyles.InputControlStandalone.StateCommon.Back.Color1 = Color.White;
            GlobalPalette.InputControlStyles.InputControlStandalone.StateCommon.Border.Color1 = Color.SteelBlue;
            GlobalPalette.InputControlStyles.InputControlStandalone.StateCommon.Border.Color2 = Color.SteelBlue;
            GlobalPalette.InputControlStyles.InputControlStandalone.StateCommon.Border.Rounding = 5;
            GlobalPalette.InputControlStyles.InputControlStandalone.StateCommon.Content.ShortText.Color1 = Color.Black;

            // Normal State
            GlobalPalette.InputControlStyles.InputControlStandalone.StateNormal.Back.Color1 = Color.White;
            GlobalPalette.InputControlStyles.InputControlStandalone.StateNormal.Border.Color1 = Color.SteelBlue;
            GlobalPalette.InputControlStyles.InputControlStandalone.StateNormal.Content.ShortText.Color1 = Color.Black;

            // Active (Focused) State
            GlobalPalette.InputControlStyles.InputControlStandalone.StateActive.Back.Color1 = Color.White;
            GlobalPalette.InputControlStyles.InputControlStandalone.StateActive.Border.Color1 = Color.DarkBlue;
            GlobalPalette.InputControlStyles.InputControlStandalone.StateActive.Content.ShortText.Color1 = Color.Black;

            // Disabled State
            GlobalPalette.InputControlStyles.InputControlStandalone.StateDisabled.Back.Color1 = Color.LightGray;
            GlobalPalette.InputControlStyles.InputControlStandalone.StateDisabled.Border.Color1 = Color.Gray;
            GlobalPalette.InputControlStyles.InputControlStandalone.StateDisabled.Content.ShortText.Color1 = Color.DarkGray;



            // ---------------- General Border Rounding ----------------
            GlobalPalette.Common.StateCommon.Border.Rounding = 10;
        }

        public static PaletteManager Instance
        {
            get { return _instance; }
        }

    }
}
