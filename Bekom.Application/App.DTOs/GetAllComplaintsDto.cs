using SubmitComplaints.Domin.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bekom.Application.NewFolderDTOs
{
    public class GetAllComplaintsDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string email { get; set; }
        public string Phone { get; set; }
        public string TextOfTheComplaint { get; set; }
        public string complaintType { get; set; }

    }
}
