using System.ComponentModel.DataAnnotations;

namespace RentACarAPI.DTOs
{
    public class AracTeslimDto
    {
        [Range(0, 100000)]
        public int EkstraKm { get; set; } = 0;

        [MaxLength(500)]
        public string? TeslimNotu { get; set; }
    }
}
