using Bekom.Domain.Dtos;
using SubmitComplaints.Domin;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bekom.Domain.Interface
{
    public interface IComplaintRepository
    {
        Task CreateComplaint(Complaints complaints);
        Task<List<Complaints>> GetAll();
        Task<Complaints> GetById(int id);
        Task<List<Complaints>> Search(ComplaintSearchDto search);
    }
}
