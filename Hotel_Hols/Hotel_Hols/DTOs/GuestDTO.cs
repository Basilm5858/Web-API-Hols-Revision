using Hotel_Hols.Models;
using System.ComponentModel.DataAnnotations;

namespace Hotel_Hols.DTOs
{
    public class GuestDTO
    {
        [Key]
        public int Id { get; set; }
        [MaxLength(100)]
        [Required]
        public string Name { get; set; } = string.Empty;
        [EmailAddress]
        [Required]
        public string Email { get; set; } = string.Empty;
        public ICollection<StaffDTO> Staff { get; set; } = new List<StaffDTO>();
        public RoomDTO? Room { get; set; }
    }
    public class UpdateGuestDTO
    {
        [Required, MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required, EmailAddress]
        public string Email { get; set; } = string.Empty;

        public List<int>? StaffIds { get; set; }
        public UpdateRoomDTO? Room { get; set; }
    }
    public class CreateGuestDTO
    {
        [Required, MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required, EmailAddress]
        public string Email { get; set; } = string.Empty;

        public List<int> StaffIds { get; set; } = new();

        public CreateRoomDTO? Room { get; set; }
    }
}
