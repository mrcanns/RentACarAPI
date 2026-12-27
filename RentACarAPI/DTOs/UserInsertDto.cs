using System.ComponentModel.DataAnnotations;

namespace RentACarAPI.DTOs
{
    public class UserInsertDto
    {
        [Required, MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required, EmailAddress, MaxLength(100)]
        public string Email { get; set; } = string.Empty;

        [Required, MinLength(6), MaxLength(50)]
        public string Password { get; set; } = string.Empty;
    }
}
