using Hotel_Hols.Models;

namespace Hotel_Hols.Repos.Interfaces
{
    public interface IGuest : IGenericRepo<Guest>
    {
        Task<ICollection<Guest>> GetAllWithStaffAndRoom();
        Task<Guest?> GetByIdWithStaffAndRoom(int id);
    }
}
