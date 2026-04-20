using SubmitComplaints.Domin.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SubmitComplaints.Domin
{
    public class Complaints
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string email { get; set; }
        public string Phone { get; set; }
        public string TextOfTheComplaint { get; set; }
        public string Ssn { get; set; }
        public ComplaintType complaintType { get; set; }//نوع الشكوى
        public Gender gender { get; set; }
        public DateTime Date { get; set; }
        public DateOnly DateOfBirth { get; set; }
        public StagesOfComplaint stagesOfComplaint { get; set; }//مرحلة الشكوى
    }
}
