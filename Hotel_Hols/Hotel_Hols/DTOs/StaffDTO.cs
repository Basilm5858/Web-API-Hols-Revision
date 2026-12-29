using System.ComponentModel.DataAnnotations;

namespace Hotel_Hols.DTOs
{
    public class StaffDTO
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
        public int DepartmentId { get; set; }
    }
    public class CreateStaffDTO
    {
        [MaxLength(100)]
        [Required]
        public string Name { get; set; } = string.Empty;
        [EmailAddress]
        [Required]
        public string Email { get; set; } = string.Empty;
        public string? Phone { get; set; } = string.Empty;
        public int DepartmentId { get; set; }
    }
    public class UpdateStaffDTO
    {
        [MaxLength(100)]
        [Required]
        public string Name { get; set; } = string.Empty;
        [EmailAddress]
        [Required]
        public string Email { get; set; } = string.Empty;
        public string? Phone { get; set; } = string.Empty;
        public int DepartmentId { get; set; }
    }
}
