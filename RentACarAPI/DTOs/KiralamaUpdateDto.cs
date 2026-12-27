using System.ComponentModel.DataAnnotations;

namespace RentACarAPI.DTOs
{
    public class KiralamaUpdateDto
    {
        public DateOnly BitisTarihi { get; set; }

        public bool DepozitoAlindiMi { get; set; } = true;

        [MaxLength(500)]
        public string? Notlar { get; set; }
    }
}
