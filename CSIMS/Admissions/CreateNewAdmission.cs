using CSIMS.BusinessLogic.DataLayer;
using CSIMS.BusinessLogic.SettingsManager;
using CSIMS.BusinessLogic.Validator;
using Krypton.Toolkit;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace CSIMS.Admissions
{
    public partial class CreateNewAdmission : KryptonForm
    {
        #region Declarations

        private static readonly GlobalFormSetup GlobalFormSetup = new GlobalFormSetup();
        private static readonly localFormSetup localFormSetup = new localFormSetup();
        private static readonly ControlSetup controlSetup = new ControlSetup();
        private static readonly AdmissionsData admissionData = new AdmissionsData();
        private static readonly AdmissionsValidations admissionValidations = new AdmissionsValidations();
        private static readonly EntryValidator entryValidator = new EntryValidator();


        #endregion
        public CreateNewAdmission()
        {
            InitializeComponent();
            FormLoad();
        }

        private void CreateNewAdmission_Load(object sender, EventArgs e)
        {
            // Method intentionally left empty.
            //naviGroup1.Show();
            
        }
        private void FormLoad()
        {
            GlobalFormSetup.StaticFormSettings(this);
            GlobalFormSetup.DynamicFormSettings(this, "Admissions - Submit : Classification: Restricted : Area: Staff@/Admin");
            localFormSetup.SetFormIcon(this);
            SetControlAppearance(this);

        }
        public void SetControlAppearance(Control parent)
        {
            foreach (Control control in parent.Controls)
            {
                if (control is KryptonTextBox textBox)
                {
                    // Set the background color to light gray
                    textBox.StateCommon.Back.Color1 = Color.LightGray;

                    // Configure the border to look sunken (pushed-in effect)
                    textBox.StateCommon.Border.DrawBorders = PaletteDrawBorders.All;
                    textBox.StateCommon.Border.Rounding = 0;
                    textBox.StateCommon.Border.Width = 1;
                    textBox.StateCommon.Border.Color1 = Color.DarkGray;
                    textBox.StateCommon.Border.Color2 = Color.DarkGray;
                    textBox.StateCommon.Border.GraphicsHint = PaletteGraphicsHint.AntiAlias;

                    // Set the content (text) color
                    textBox.StateCommon.Content.Color1 = Color.Black;
                    textBox.StateCommon.Content.Font = new Font(SystemFonts.DefaultFont.FontFamily, 12);
                    textBox.StateCommon.Content.Padding = new Padding(7);
                }
                else if (control is KryptonLabel label)
                {
                    // Set the label text color and font
                    label.StateCommon.ShortText.Color1 = Color.Black;
                    label.StateCommon.ShortText.Font = new Font(SystemFonts.DefaultFont.FontFamily, 12);
                }
                else if (control is KryptonButton button)
                {
                    // Set the button background color and text color
                    button.StateCommon.Back.Color1 = Color.Gray;
                    button.StateCommon.Back.Color2 = Color.DarkGray;
                    button.StateCommon.Content.ShortText.Color1 = Color.White;
                    button.StateCommon.Content.ShortText.Font = new Font(SystemFonts.DefaultFont.FontFamily, 12);
                }
                else
                {
                    // Recursively apply to child controls
                    SetControlAppearance(control);
                }
            } 
        }

        private void kryptonTextBox1_TextChanged(object sender, EventArgs e)
        {
            // Method intentionally left empty.
        }
    }


    }

