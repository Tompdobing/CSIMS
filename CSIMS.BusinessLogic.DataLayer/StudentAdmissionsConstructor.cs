using Krypton.Toolkit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSIMS.BusinessLogic.DataLayer
{
    public class StudentAdmissionsConstructor
    {

       
            public KryptonTextBox Forename { get; set; }
            public KryptonTextBox Surname { get; set; }
            public KryptonComboBox Gender { get; set; }
            public KryptonDateTimePicker DOB { get; set; }
            public KryptonDateTimePicker dOB {  get; set; }
            public KryptonComboBox Nationality { get; set; }
            public KryptonTextBox AddressLine1 { get; set; }
            public KryptonTextBox AddressLine2 { get; set; }
            public KryptonTextBox County { get; set; }
            public KryptonTextBox Postcode { get; set; }
            public KryptonTextBox ParentName { get; set; }
            public KryptonComboBox ParentRelationship { get; set; }
            public KryptonCheckBox ParentalResponsibilty { get; set; }
            public KryptonTextBox ParContactNumber { get; set; }
            public KryptonTextBox ParMobileNumber { get; set; }
            public KryptonTextBox ParWorkNumber { get; set; }
            public KryptonTextBox ParAddrLine1 { get; set; }
            public KryptonTextBox ParAddrLine2 { get; set; }
            public KryptonTextBox ParCounty { get; set; }
            public KryptonTextBox ParPostcode { get; set; }
            public KryptonTextBox PreviousSchool { get; set; }
            public KryptonTextBox PointofContact { get; set; }
            public KryptonTextBox ContactNumber { get; set; }
            public KryptonComboBox BehaviourLevel { get; set; }
            public KryptonComboBox Ethnicity { get; set; }
            public KryptonCheckBox LearningDifficulties { get; set; }
            public KryptonComboBox Transport { get; set; }
            public KryptonCheckBox CanWalkHome { get; set; }
            public KryptonCheckBox SocialServiceFlag { get; set; }
            public KryptonCheckBox ChildInNeedPlan { get; set; }
            public KryptonCheckBox ParentsSeperated { get; set; }
            public KryptonTextBox AdmissionNotes { get; set; }
        }

    }

