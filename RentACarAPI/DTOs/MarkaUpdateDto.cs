using System.ComponentModel.DataAnnotations;

namespace RentACarAPI.DTOs
{
    public class MarkaUpdateDto
    {
        [Required, MaxLength(100)]
        public string Ad { get; set; } = string.Empty;

        [Required, MaxLength(50)]
        public string Kategori { get; set; } = string.Empty;

        [MaxLength(100)]
        public string? Ulke { get; set; }
    }
}
