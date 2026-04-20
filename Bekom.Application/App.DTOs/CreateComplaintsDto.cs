using SubmitComplaints.Domin.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bekom.Application.NewFolderDTOs
{
    public class CreateComplaintsDto
    {
        [Required(ErrorMessage = "Name is required")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress]
        public string Email { get; set; }

        [Required(ErrorMessage = "Phone is required")]
        [Phone]
        public string Phone { get; set; }

        [Required(ErrorMessage = "Complaint text is required")]
        [StringLength(1000, MinimumLength = 10)]
        public string TextOfTheComplaint { get; set; }

        [Required(ErrorMessage = "SSN is required")]
        [RegularExpression(@"^\d{14}$", ErrorMessage = "SSN must be 14 digits")]
        public string Ssn { get; set; }

        [Required]
        public ComplaintType ComplaintType { get; set; }

        [Required]
        public Gender Gender { get; set; }
        [Required]
        public DateOnly DateOfBirth { get; set; }

    }
}
