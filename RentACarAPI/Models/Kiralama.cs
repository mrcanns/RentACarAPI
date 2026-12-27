using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RentACarAPI.Models
{
    [Table("Kiralamalar")]
    public class Kiralama
    {
        [Key]
        public int Id { get; set; }

        public int AracId { get; set; }
        public Arac Arac { get; set; } = null!;

        public int MusteriId { get; set; }
        public Musteri Musteri { get; set; } = null!;

        public DateOnly BaslangicTarihi { get; set; }

        public DateOnly BitisTarihi { get; set; }

        public DateOnly? TeslimTarihi { get; set; }

        public int BaslangicKm { get; set; }

        public int EklenenKm { get; set; }

        public int? BitisKm { get; set; }

        public int GunSayisi { get; set; }

        public decimal GunlukUcret { get; set; }

        public decimal ToplamUcret { get; set; }

        public decimal DepozitoTutari { get; set; }

        public bool DepozitoAlindiMi { get; set; } = true;

        [Required, MaxLength(30)]
        public string Durum { get; set; } = "Aktif";

        [MaxLength(500)]
        public string? Notlar { get; set; }

        public bool AktifMi { get; set; } = true;
    }
}
