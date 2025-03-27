using CSIMS.BusinessLogic.SettingsManager;
using Krypton.Toolkit;
using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

public class BaseForm : KryptonForm
{
    public BaseForm()
    {
        // Do not call InitializeComponent here
        this.PaletteMode = PaletteMode.Custom;
        this.Palette = PaletteManager.Instance.GlobalPalette;
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        PaletteManager.Instance.ApplyPaletteToControls(this);
    }
}
