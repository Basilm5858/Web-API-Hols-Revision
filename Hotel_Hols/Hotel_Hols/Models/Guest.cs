using System.ComponentModel.DataAnnotations;

namespace Hotel_Hols.Models
{
    public class Guest
    {
        [Key]
        public int Id { get; set; }
        [MaxLength(100)]
        [Required]
        public string Name { get; set; } = string.Empty;
        [EmailAddress]
        [Required]
        public string Email { get; set; } = string.Empty;
        public ICollection<Staff> Staff { get; set; } = new List<Staff>();
        public Room? Room { get; set; }
        public int? RoomId { get; set; }
    }
}
