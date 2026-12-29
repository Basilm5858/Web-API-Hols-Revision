using System.ComponentModel.DataAnnotations;

namespace Hotel_Hols.Models
{
    public class Staff
    {
        [Key]
        public int Id { get; set; }
        [MaxLength(100)]
        [Required]
        public string Name { get; set; } = string.Empty;
        [EmailAddress]
        [Required]
        public string Email { get; set; } = string.Empty;
        public string? Phone { get; set; } = string.Empty;
        public ICollection<Guest> Guests { get; set; } = new List<Guest>();
        public Department department { get; set; }
        public int DepartmentId { get; set; }
    }
}
