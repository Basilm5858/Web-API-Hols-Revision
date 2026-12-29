using Hotel_Hols.Data;
using Hotel_Hols.DTOs;
using Hotel_Hols.Models;
using Hotel_Hols.Repos.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Hotel_Hols.Repos.Implementations
{
    public class StaffCustomRepo : GenericRepo<Staff>, IStaff
    {
        private readonly My_app_context _context;
        public StaffCustomRepo(My_app_context context) : base(context)
        {
            _context = context;
        }

        public async Task<Staff?> GetByIdWithDepartment(int id)
        {
            return await _context.Staff
                .Include(x => x.department)
                .FirstOrDefaultAsync(x => x.Id == id);
        }
    }
}
