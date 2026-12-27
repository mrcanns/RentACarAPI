using System.ComponentModel.DataAnnotations;

namespace RentACarAPI.DTOs
{
    public class UserUpdateDto
    {
        [Required, MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required, EmailAddress, MaxLength(100)]
        public string Email { get; set; } = string.Empty;

        [Required, MaxLength(20)]
        public string Role { get; set; } = "User";
    }
}
