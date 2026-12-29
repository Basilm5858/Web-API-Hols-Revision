using AutoMapper;
using Hotel_Hols.DTOs;
using Hotel_Hols.Models;
using Hotel_Hols.Repos.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Hotel_Hols.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StaffController : ControllerBase
    {
        private readonly IStaff _repo;
        private readonly IMapper _mapper;
        public StaffController(IStaff repo,IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }
        [HttpPost("AddStaff")]
        public async Task<IActionResult> AddStaff(CreateStaffDTO dto)
        {
            if(dto == null)
            {
                return BadRequest("No Data");
            }

            if (dto.DepartmentId <= 0)
            {
                return BadRequest("enter valid department id");
            }

            var department = _repo.GetById(dto.DepartmentId);
            if(department == null)
            {
                return BadRequest("Department Not Found");
            }

            var staff = new Staff
            {
                DepartmentId = dto.DepartmentId,
                Email = dto.Email,
                Name = dto.Name,
                Phone = dto.Phone,
            };

            await _repo.Add(staff);
            await _repo.Save();
            return Ok("Staff Added Sccussfully");
        }

        [HttpGet("GetById")]
        public async Task<IActionResult> GetById(int id)
        {
            var staff = await _repo.GetByIdWithDepartment(id);
            if(staff == null)
            {
                return BadRequest("Staff Not Found");
            }

            var res = _mapper.Map<StaffDTO>(staff);
            return Ok(res);
        }

    }
}
