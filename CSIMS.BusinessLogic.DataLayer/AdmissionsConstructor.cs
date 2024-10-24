using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSIMS.BusinessLogic.DataLayer
{
    public class StudentAdmissionDto
    {
        public string Forename { get; set; }
        public string Surname { get; set; }
        public string Gender { get; set; }
        public DateTime DOB { get; set; }
        public string Nationality { get; set; }
        public string AddressLine1 { get; set; }
        public string AddressLine2 { get; set; }
        public string County { get; set; }
        public string Postcode { get; set; }
        public string ParentName { get; set; }
        public string ParentRelationship { get; set; }
        public bool ParentalResponsibility { get; set; }
        public string ParContactNumber { get; set; }
        public string ParMobileNumber { get; set; }
        public string ParWorkNumber { get; set; }
        public string ParAddrLine1 { get; set; }
        public string ParAddrLine2 { get; set; }
        public string ParCounty { get; set; }
        public string ParPostcode { get; set; }
        public string PreviousSchool { get; set; }
        public string PointOfContact { get; set; }
        public string ContactNumber { get; set; }
        public string BehaviourLevel { get; set; }
        public string Ethnicity { get; set; }
        public string LearningDifficulties { get; set; }
        public string Religion { get; set; }
        public string Transport { get; set; }
        public bool CanWalkHome { get; set; }
        public bool SocialServiceFlag { get; set; }
        public bool ChildInNeedPlan { get; set; }
        public bool ParentsSeparated { get; set; }
        public string AdmissionNotes { get; set; }
        public string MotherTongue { get; set; }
    }
}
