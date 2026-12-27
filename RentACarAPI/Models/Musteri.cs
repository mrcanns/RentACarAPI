using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RentACarAPI.Models
{
    [Table("Musteriler")]
    public class Musteri
    {
        [Key]
        public int Id { get; set; }

        [Required, StringLength(11, MinimumLength = 11)]
        public string TcKimlikNo { get; set; } = string.Empty;

        [Required, MaxLength(60)]
        public string Ad { get; set; } = string.Empty;

        [Required, MaxLength(60)]
        public string Soyad { get; set; } = string.Empty;

        [Required, MaxLength(20)]
        public string Telefon { get; set; } = string.Empty;

        [Required, MaxLength(100)]
        public string Eposta { get; set; } = string.Empty;

        [Required, MaxLength(250)]
        public string Adres { get; set; } = string.Empty;

        public DateOnly DogumTarihi { get; set; }

        [Required, MaxLength(30)]
        public string EhliyetNo { get; set; } = string.Empty;

        [Required, MaxLength(10)]
        public string EhliyetSinifi { get; set; } = "B";

        public DateOnly EhliyetAlisTarihi { get; set; }

        public bool AktifMi { get; set; } = true;

        public List<Kiralama> Kiralamalar { get; set; } = new();
    }
}
