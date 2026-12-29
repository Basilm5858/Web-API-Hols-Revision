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
    public class GuestController : ControllerBase
    {
        private readonly IGuest _repo;
        private readonly IMapper _mapper;
        public GuestController(IGuest repo,IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        [HttpPost("Add")]
        public async Task<IActionResult> Add(CreateGuestDTO dto)
        {
            if (dto == null)
            {
                return BadRequest("No Data");
            }

            var res = _mapper.Map<Guest>(dto);
            await _repo.Save();

            return Ok("Added Successfully");
        }

        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAllGuests()
        {
            var guests = await _repo.GetAllWithStaffAndRoom();

            if(guests == null)
            {
                return BadRequest("No Data");
            }

            var res = _mapper.Map<ICollection<GuestDTO>>(guests);

            return Ok(res);
        }

        [HttpPut("Update")]
        public async Task<IActionResult> Update(int id,UpdateGuestDTO dto)
        {
            var guests = await _repo.GetByIdWithStaffAndRoom(id);

            if (guests == null)
            {
                return BadRequest("Not Found");
            }

            _mapper.Map(dto, guests);
            await _repo.Save();

            return Ok("Updated Successfully");
        }

        [HttpDelete("Delete")]
        public async Task<IActionResult> Delete(int id)
        {
            var guests = await _repo.GetByIdWithStaffAndRoom(id);

            if (guests == null)
            {
                return BadRequest("Not Found");
            }

            _repo.Remove(guests);
            await _repo.Save();

            return Ok("Removed Successfully");
        }
    }
}
