using Hotel_Hols.DTOs;
using Hotel_Hols.Models;
using Hotel_Hols.Repos.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Hotel_Hols.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DepartmentController : ControllerBase
    {
        private readonly IGenericRepo<Department> _repo;
        public DepartmentController(IGenericRepo<Department> repo)
        {
            _repo = repo;
        }
        [HttpPost("AddDepartment")]
        public async Task<IActionResult> AddDepartment(CreateDepartmentDTO dto)
        {
            if(dto == null)
            {
                return BadRequest("No Data");
            }
            var dep = new Department
            {
                Name = dto.Name,
                Description = dto.Description,
            };
            await _repo.Add(dep);
            await _repo.Save();
            return Ok("Department Created Successfully");
        }
    }
}
