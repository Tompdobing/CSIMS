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

        private PaletteManager() 
        {
            //Set Base Palette Mode
            GlobalPalette = new KryptonCustomPaletteBase();
            
            // Form Background
            GlobalPalette.BasePaletteMode = PaletteMode.SparkleBlue;

            //Common Button Style
            GlobalPalette.ButtonStyles.ButtonCommon.OverrideDefault.Back.Color1 = Color.SteelBlue;
            GlobalPalette.ButtonStyles.ButtonCommon.OverrideDefault.Back.Color2 = Color.LightSteelBlue;
            GlobalPalette.ButtonStyles.ButtonCommon.OverrideDefault.Border.Color1 = Color.DarkBlue;
            GlobalPalette.ButtonStyles.ButtonCommon.OverrideDefault.Border.Color2 = Color.DarkBlue;
            GlobalPalette.ButtonStyles.ButtonCommon.StateNormal.Back.Color1 = Color.SteelBlue;
            GlobalPalette.ButtonStyles.ButtonCommon.StateNormal.Back.Color2 = Color.LightSteelBlue;
            GlobalPalette.ButtonStyles.ButtonCommon.StateNormal.Border.Color1 = Color.DarkBlue;
            GlobalPalette.ButtonStyles.ButtonCommon.StateNormal.Border.Color2 = Color.DarkBlue;
            GlobalPalette.ButtonStyles.ButtonCommon.StateNormal.Content.ShortText.Color1 = Color.White;

            // Common Textbox Style56
            GlobalPalette.InputControlStyles.InputControlCommon.StateCommon.Back.Color1 = Color.Red;
            GlobalPalette.InputControlStyles.InputControlCommon.StateCommon.Back.Color2 = Color.Red;
            GlobalPalette.InputControlStyles.InputControlCommon.StateNormal.Back.Color1 = Color.Red;
            GlobalPalette.InputControlStyles.InputControlCommon.StateNormal.Back.Color2 = Color.Red;
            GlobalPalette.InputControlStyles.InputControlCommon.StateActive.Back.Color1 = Color.Red;
            GlobalPalette.InputControlStyles.InputControlCommon.StateActive.Back.Color2 = Color.Red;
            //GlobalPalette.InputControlStyles.InputControlCommon.StateActive.Content.ShortText.Color1 = Color.Green;

            //GlobalPalette.InputControlStyles.InputControlCommon.StateNormal.Back.Color1 = Color.Black;

        }

        public static PaletteManager Instance
        {
            get
            {
                return _instance;
            }
        }
    }
}
