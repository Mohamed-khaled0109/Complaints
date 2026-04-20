using Bekom.Application.NewFolderDTOs;
using Bekom.Domain.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bekom.Application.nInterface
{
    public interface IComplainServic
    {
        Task CreateComplaints(CreateComplaintsDto createComplaintsDto);
        Task<List<GetAllComplaintsDto>> GetAll();
        Task<GetComplaintsDto> GetById(int id);
        Task<List<GetAllComplaintsDto>> search(ComplaintSearchDto search);
    }
}
