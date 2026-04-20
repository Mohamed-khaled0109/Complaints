using Bekom.Application.NewFolderDTOs;
using Bekom.Application.nInterface;
using Bekom.Domain.Dtos;
using Bekom.Domain.Interface;
using SubmitComplaints.Domin;
using SubmitComplaints.Domin.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bekom.Application.NewFolder
{
    public class SubmitComplaintsServices: IComplainServic
    {
        private readonly IComplaintRepository complaintRepository;

        public SubmitComplaintsServices(IComplaintRepository complaintRepository)
        {
            this.complaintRepository = complaintRepository;
        }

        public async Task CreateComplaints(CreateComplaintsDto createComplaintsDto)
        {
            var complaints = new Complaints
            {
                Name = createComplaintsDto.Name,
                Ssn = createComplaintsDto.Ssn,
                Phone = createComplaintsDto.Phone,
                email = createComplaintsDto.Email,
                TextOfTheComplaint = createComplaintsDto.TextOfTheComplaint,
                gender = createComplaintsDto.Gender,
                complaintType = createComplaintsDto.ComplaintType,
                Date = DateTime.Now,
                DateOfBirth = createComplaintsDto.DateOfBirth,
            };
            if (createComplaintsDto.ComplaintType == ComplaintType.normal)
            {
                complaints.stagesOfComplaint = StagesOfComplaint.Guidance;
            }
            else
            {
                complaints.stagesOfComplaint = StagesOfComplaint.FollowUp;

            }
            await complaintRepository.CreateComplaint(complaints);
        }

        public async Task<List<GetAllComplaintsDto>> GetAll()
        {
            var complaints = await complaintRepository.GetAll();
            var complaintsDto = complaints.Select(c => new GetAllComplaintsDto
            {
                Id = c.Id,
                Name = c.Name,
                Phone = c.Phone,
                email = c.email,
                TextOfTheComplaint = c.TextOfTheComplaint,
                complaintType = c.complaintType == ComplaintType.normal ? "normal" : "urgent",
            }).ToList();
            return complaintsDto;
        }

        public async Task<GetComplaintsDto> GetById(int id)
        {
            var complaints = await complaintRepository.GetById(id);
            var complaintsDto = new GetComplaintsDto
            {
                Id = complaints.Id,
                Name = complaints.Name,
                Phone = complaints.Phone,
                email = complaints.email,
                TextOfTheComplaint = complaints.TextOfTheComplaint,
                complaintType = complaints.complaintType == ComplaintType.normal ? "normal" : "urgent",
                gender = complaints.gender == Gender.Male ? "male" : "female",
                Date = complaints.Date,
                DateOfBirth = complaints.DateOfBirth,
                stagesOfComplaint = complaints.stagesOfComplaint switch
                {
                    StagesOfComplaint.Guidance => "Guidance",
                    StagesOfComplaint.FollowUp => "FollowUp",
                    StagesOfComplaint.Registration => "Registration",
                    StagesOfComplaint.Verification => "Verification",
                    StagesOfComplaint.Review => "Review",
                    StagesOfComplaint.Closing => "Closing",
                    _ => "Unknown"
                },
                Ssn = complaints.Ssn
            };
            return complaintsDto;
        }

        public async Task<List<GetAllComplaintsDto>> search(ComplaintSearchDto search)
        {
            var complaints = await complaintRepository.Search(search);
            var complaintsDto = complaints.Select(c => new GetAllComplaintsDto
            {
                Id = c.Id,
                Name = c.Name,
                Phone = c.Phone,
                email = c.email,
                TextOfTheComplaint = c.TextOfTheComplaint,
                complaintType = c.complaintType == ComplaintType.normal ? "normal" : "urgent",
            }).ToList();
            return complaintsDto;
        }
    }
}
