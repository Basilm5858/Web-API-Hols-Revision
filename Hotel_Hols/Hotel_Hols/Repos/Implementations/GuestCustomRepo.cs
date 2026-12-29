using Hotel_Hols.Data;
using Hotel_Hols.Models;
using Hotel_Hols.Repos.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Hotel_Hols.Repos.Implementations
{
    public class GuestCustomRepo : GenericRepo<Guest>, IGuest
    {
        private readonly My_app_context _context;
        public GuestCustomRepo(My_app_context context) : base(context)
        {
            _context = context;
        }

        public async Task<ICollection<Guest>> GetAllWithStaffAndRoom()
        {
            return await _context.Guests
                .Include(x => x.Staff)
                .Include(x => x.Room)
                .ToListAsync();
        }
        public async Task<Guest?> GetByIdWithStaffAndRoom(int id)
        {
            return await _context.Guests
                .Include(x => x.Staff)
                .Include(x => x.Room)
                .FirstOrDefaultAsync(x => x.Id == id);
        }
    }
}
