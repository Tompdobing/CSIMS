using Krypton.Toolkit;

namespace CSIMS.BusinessLogic.DataLayer
{
    public class StudentAdmissionParameters
    {
        public KryptonTextBox AddressLine1 { get; set; }
        public KryptonTextBox AddressLine2 { get; set; }
        public KryptonTextBox AdmissionNotes { get; set; }
        public KryptonCheckBox AdoptionFlag { get; set; }
        public KryptonComboBox BehaviourLevel { get; set; }
        public KryptonCheckBox CanSchoolAdministerMeds { get; set; }
        public KryptonCheckBox CanWalkHome { get; set; }
        public KryptonComboBox County { get; set; }
        public KryptonTextBox CreatedBy { get; set; }
        public KryptonCheckBox CustodyAgreement { get; set; }
        public KryptonCheckBox DangerousStudent { get; set; }
        public KryptonDateTimePicker DOB { get; set; }
        public KryptonCheckBox EmergencyCanPickUp { get; set; }
        public KryptonTextBox EmergencyContactName { get; set; }
        public KryptonTextBox EmergencyEmailAddress { get; set; }
        public KryptonComboBox EmergencyRelationship { get; set; }
        public KryptonTextBox EmergencyTelephoneNumber { get; set; }
        public KryptonTextBox EmergencyWorkNumber { get; set; }
        public KryptonComboBox Ethnicity { get; set; }
        public KryptonTextBox Forename { get; set; }
        public KryptonComboBox Gender { get; set; }
        public KryptonTextBox Middlename { get; set; }
        public KryptonComboBox ModeOfTransport { get; set; }
        public KryptonCheckBox NameMediaAuth { get; set; }
        public KryptonComboBox Nationality { get; set; }
        public KryptonTextBox ParentContactNumber { get; set; }
        public KryptonCheckBox ParentalResponsibility { get; set; }
        public KryptonTextBox ParentEmailAddress { get; set; }
        public KryptonTextBox ParentForename { get; set; }
        public KryptonCheckBox ParentsSeperated { get; set; }
        public KryptonTextBox ParentSurname { get; set; }
        public KryptonCheckBox ParentMedicalConsent { get; set; }
        public string PhotoLocation { get; set; }
        public KryptonCheckBox PhotoMediaAuth { get; set; }
        public KryptonTextBox PostalCode { get; set; }
        public KryptonTextBox PreferredName { get; set; }
        public KryptonCheckBox PreviousCustodyAgreement { get; set; }
        public KryptonComboBox PrimaryLanguage { get; set; }
        public KryptonComboBox Relationship { get; set; }
        public KryptonComboBox Religion { get; set; }
        public KryptonCheckBox SEN { get; set; }
        public KryptonCheckBox SeriousMedicalFlag { get; set; }
        public KryptonCheckBox SocialServiceFlag { get; set; }
        public KryptonTextBox Surname { get; set; }
        public KryptonCheckBox YPOnAntiDep { get; set; }
    }

}
