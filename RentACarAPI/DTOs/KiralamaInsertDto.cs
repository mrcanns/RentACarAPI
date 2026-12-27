using System.ComponentModel.DataAnnotations;

namespace RentACarAPI.DTOs
{
    public class KiralamaInsertDto
    {
        [Range(1, int.MaxValue)]
        public int AracId { get; set; }

        [Range(1, int.MaxValue)]
        public int MusteriId { get; set; }

        public DateOnly BaslangicTarihi { get; set; }

        public DateOnly BitisTarihi { get; set; }

        [Range(1, 100000, ErrorMessage = "Eklenecek KM değeri en az 1 olmalıdır.")]
        public int EklenenKm { get; set; }

        public bool DepozitoAlindiMi { get; set; } = true;

        [MaxLength(500)]
        public string? Notlar { get; set; }
    }
}
