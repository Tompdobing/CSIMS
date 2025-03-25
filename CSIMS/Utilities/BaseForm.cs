using CSIMS.BusinessLogic.SettingsManager;
using Krypton.Toolkit;
using System;
using System.Linq;
using System.Windows.Forms;

public class BaseForm : KryptonForm
{
    public BaseForm()
    {
        // Do not call InitializeComponent here
        this.Palette = PaletteManager.Instance.GlobalPalette;
        this.PaletteMode = PaletteMode.Custom;
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        ApplyPaletteToTextBoxes(this);
    }

    private void ApplyPaletteToTextBoxes(Control parent)
    {
        foreach (Control control in parent.Controls)
        {
            if (control is KryptonTextBox textBox)
            {
                textBox.Palette = PaletteManager.Instance.GlobalPalette;
                textBox.PaletteMode = PaletteMode.Custom;
            }
            // Recursively apply to child controls
            if (control.HasChildren)
            {
                ApplyPaletteToTextBoxes(control);
            }
        }
    }
}
