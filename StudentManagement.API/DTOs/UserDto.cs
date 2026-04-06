using System.ComponentModel.DataAnnotations;

namespace StudentManagement.API.DTOs
{
    public class UserDto
    {
        [Required]
        [StringLength(50)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [MinLength(6)]
        public string Password { get; set; } = string.Empty;
    }
}
