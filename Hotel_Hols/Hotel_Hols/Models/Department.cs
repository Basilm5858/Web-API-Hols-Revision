using System.ComponentModel.DataAnnotations;

namespace Hotel_Hols.Models
{
    public class Department
    {
        [Key]
        public int Id { get; set; }
        [MaxLength(50)]
        [Required]
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; } = string.Empty;
        public ICollection<Staff> Staff { get; set; } = new List<Staff>();
    }
}
