using Bekom.Application.NewFolderDTOs;
using Bekom.Application.nInterface;
using Bekom.Domain.Dtos;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Runtime.CompilerServices;

namespace BekomProject.Presntation.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ComplaintController : ControllerBase
    {
        private readonly IComplainServic complainServic;

        public ComplaintController(IComplainServic complainServic)
        {
            this.complainServic = complainServic;
        }

        [HttpPost("AddComplain")]
        public async Task<IActionResult> AddComplain([FromBody] CreateComplaintsDto complainDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(new
                {
                    Message = "Invalid complaint data",
                    Errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage)
                });
            }
            try
            {
                await complainServic.CreateComplaints(complainDto);
                return Ok(new
                {
                    success = true,
                    Message = "Complaint added successfully",

                });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new
                {
                    success = false,
                    Message = "Invalid operation",
                    Error = ex.Message
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    Message = "An error occurred while adding the complaint",
                    Error = ex.Message
                });


            }
        }
        [HttpGet("GetAllComplaints")]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                return Ok(new
                {
                    success = true,
                    Message = "Complaints retrieved successfully",
                    Data = await complainServic.GetAll()
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    success = false,
                    Message = "An error occurred while retrieving complaints",
                    Error = ex.Message
                });
            }
        }
        [HttpGet("GetComplaintById/{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                return Ok(new
                {
                    success = true,
                    Message = "Complaint retrieved successfully",
                    Data = await complainServic.GetById(id)
                });
            }
            catch(InvalidOperationException ex)
            {
                return NotFound(new
                {
                    success = false,
                    Message = "Complaint not found",
                    Error = ex.Message
                });
            }   
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    success = false,
                    Message = "An error occurred while retrieving the complaint",
                    Error = ex.Message
                });
            }
        }
        [HttpPost("SearchComplaints")]
        public async Task<IActionResult> search(ComplaintSearchDto complaintSearchDto)
        {
            try
            {
                var results = await complainServic.search(complaintSearchDto);
                return Ok(new
                {
                    success = true,
                    Message = "Search completed successfully",
                    Data = results
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    success = false,
                    Message = "An error occurred while searching for complaints",
                    Error = ex.Message
                });
            }
        }
    }
}
