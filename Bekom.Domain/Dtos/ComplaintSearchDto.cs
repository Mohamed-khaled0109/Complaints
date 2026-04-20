using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bekom.Domain.Dtos
{
    public class ComplaintSearchDto
    {
        public string? Name { get; set; }
        public string? Ssn { get; set; }
        public DateTime? DateFrom { get; set; }
        public DateTime? DateTo { get; set; }
    }
}
