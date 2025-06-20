using CSIMS.BusinessLogic.SettingsManager;
using Krypton.Toolkit;
using Krypton.Toolkit.Suite.Extended.AdvancedDataGridView;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CSIMS.Admissions
{
    public partial class NewAdmissionNote : KryptonForm
    {
        private static readonly GlobalFormSetup GlobalFormSetup = new GlobalFormSetup();
        private static readonly localFormSetup localFormSetup = new localFormSetup();
        private static readonly ControlSetup controlSetup = new ControlSetup();

        public NewAdmissionNote()
        {
            InitializeComponent();
            FormLoad();
        }

        private void NewAdmissionNote_Load(object sender, EventArgs e)
        {

        }

        private void FormLoad()
        {
            GlobalFormSetup.StaticFormSettings(this);
            GlobalFormSetup.DynamicFormSettings(this, "Admissions - Notes");
            localFormSetup.SetFormIcon(this);
            //Size = new System.Drawing.Size(1215, 936);
            

            


        }

        private void kryptonButton1_Click(object sender, EventArgs e)
        {
            localFormSetup.AdmissionNoteDetails = AdmiDetParAddrDettxt.Text.ToString();

            // Assuming NewAdmissionsImproved is already open or you have a reference to it


            this.Close();
        }

        private void NewAdmissionNote_FormClosed(object sender, FormClosedEventArgs e)
        {
            //AdmissionTestForm newAdmissionsImproved = (AdmissionTestForm)Application.OpenForms["NewAdmissionsImproved"];
            //if (newAdmissionsImproved != null)
            //{
                //newAdmissionsImproved.AddAdmissionNoteRow(localFormSetup.AdmissionNoteDetails);
            //}
        }

        private void kryptonButton2_Click(object sender, EventArgs e)
        {
            localFormSetup.AdmissionNoteDetails = null;
            Close();
        }
    }

}
