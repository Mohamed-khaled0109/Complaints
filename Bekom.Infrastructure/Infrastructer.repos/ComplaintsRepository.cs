using Bekom.Domain.Dtos;
using Bekom.Domain.Interface;
using Microsoft.EntityFrameworkCore;
using SubmitComplaints.Domin;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bekom.Infrastructure.NewFolder
{
    public class ComplaintsRepository: IComplaintRepository
    {
        private readonly Context context;

        public ComplaintsRepository(Context context)
        {
            this.context = context;
        }

        public async Task CreateComplaint(Complaints complaints)
        {
            await context.Complaints.AddAsync(complaints);
            await context.SaveChangesAsync();
        }
        public async Task<List<Complaints>> GetAll()
        {
            return await context.Complaints.ToListAsync();
        }

        public async Task<Complaints>GetById(int id)
        {
            var complaints=await context.Complaints.FirstOrDefaultAsync(x=>x.Id==id);
            if (complaints == null)
            {
                throw new InvalidOperationException($"Complaint with ID {id} not found.");
            }
            return complaints;
        }

        public async Task<List<Complaints>> Search(ComplaintSearchDto search)
        {
            var query = context.Complaints.AsQueryable();

            if (!string.IsNullOrWhiteSpace(search.Name))
            {
                query = query.Where(c => c.Name.Contains(search.Name));
            }
            if (!string.IsNullOrWhiteSpace(search.Ssn))
            {
                query = query.Where(c => c.Ssn == search.Ssn);
            }
            if (search.DateFrom.HasValue)
            {
                query = query.Where(c => c.Date >= search.DateFrom.Value);
            }
            if (search.DateTo.HasValue)
            {
                query = query.Where(c => c.Date <= search.DateTo.Value);
            }

            return await query.ToListAsync();
        }

    }
}
