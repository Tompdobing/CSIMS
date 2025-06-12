using CSIMS.BusinessLogic.DataLayer;
using CSIMS.BusinessLogic.SettingsManager;
using CSIMS.BusinessLogic.Validator;
using CSIMS.Utilities;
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
    public partial class CreateNewAdmission : BaseForm
    {
        #region Declarations

        private static readonly GlobalFormSetup GlobalFormSetup = new GlobalFormSetup();
        private static readonly localFormSetup localFormSetup = new localFormSetup();
        private static readonly ControlSetup controlSetup = new ControlSetup();
        private static readonly AdmissionsData admissionData = new AdmissionsData();
        #pragma warning disable S1144 // Disables warning 1591
        private static readonly AdmissionsValidations admissionValidations = new AdmissionsValidations();
        private static readonly EntryValidator entryValidator = new EntryValidator();
        private bool isFormLocked = false;
        private bool isMessageBoxShown = false; // Declare the isMessageBoxShown variable here
        #pragma warning restore S1144 // Disables warning 1591

        #endregion
        public CreateNewAdmission()
        {
            InitializeComponent();
        }

        private void CreateNewAdmission_Load(object sender, EventArgs e)
        {

        }

        private void FormLoad()
        {
            GlobalFormSetup.StaticFormSettings(this);
            GlobalFormSetup.DynamicFormSettings(this, "Admissions - Submit : Classification: Restricted : Area: Staff/Admin");
            localFormSetup.SetFormIcon(this);
            Size = new System.Drawing.Size(1215, 936);
            //SetControlFormat();
            PaletteManager.Instance.ApplyPaletteToControls(this);
            //controlSetup.PopulateAdmissionsComboboxes(AdmiDetGenderCmb, AdmiDetReligion, AdmiDetResidStatcmb,AdmiDetCountyCmb, AdmiDetCountryCmb,AdmiDetParRelationshipcmd, AdmiDetParRelationshipcmd);
            //AdmiDetPostalCodetxt.MaxLength = 8;
            //AdmiBasNotesDGV.Columns.Add("NoteText", "NoteText");
            //PopulateRandomData();
            //LockdownAdmiBasNotesDGV();


        }

        private void SetControlFormat()
        {
            //AdmiDetAgetxt.ReadOnly = true;
        }
    }
}
