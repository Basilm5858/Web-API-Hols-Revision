using System.ComponentModel.DataAnnotations;

namespace Hotel_Hols.DTOs
{
    public class CreateDepartmentDTO
    {
        [MaxLength(50)]
        [Required]
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; } = string.Empty;
    }
    public class DepartmentDTO
    {
        [Key]
        public int Id { get; set; }
        [MaxLength(50)]
        [Required]
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; } = string.Empty;
    }
}
