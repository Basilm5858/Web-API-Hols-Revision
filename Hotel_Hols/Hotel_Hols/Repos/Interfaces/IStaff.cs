using Hotel_Hols.DTOs;
using Hotel_Hols.Models;

namespace Hotel_Hols.Repos.Interfaces
{
    public interface IStaff : IGenericRepo<Staff>
    {
        Task<Staff?> GetByIdWithDepartment(int id);
    }
}
