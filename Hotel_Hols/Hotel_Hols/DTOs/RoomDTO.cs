using System.ComponentModel.DataAnnotations;

namespace Hotel_Hols.DTOs
{
    public class RoomDTO
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string RoomNumber { get; set; } = string.Empty;
        [Required]
        [MaxLength(50)]
        public string Type { get; set; } = string.Empty;
    }
    public class UpdateRoomDTO
    {
        [Required]
        public string RoomNumber { get; set; } = string.Empty;
        [Required]
        [MaxLength(50)]
        public string Type { get; set; } = string.Empty;
    }
    public class CreateRoomDTO
    {
        [Required]
        public string RoomNumber { get; set; } = string.Empty;
        [Required]
        [MaxLength(50)]
        public string Type { get; set; } = string.Empty;
    }
}
