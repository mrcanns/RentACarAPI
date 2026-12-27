using System.ComponentModel.DataAnnotations;

namespace RentACarAPI.DTOs
{
    public class MusteriInsertDto
    {
        [Required, RegularExpression(@"^[1-9][0-9]{10}$", ErrorMessage = "TC Kimlik No 11 haneli rakam olmalı ve 0 ile başlamamalıdır.")]
        public string TcKimlikNo { get; set; } = string.Empty;

        [Required, MaxLength(60)]
        public string Ad { get; set; } = string.Empty;

        [Required, MaxLength(60)]
        public string Soyad { get; set; } = string.Empty;

        [Required, MaxLength(20)]
        public string Telefon { get; set; } = string.Empty;

        [Required, EmailAddress, MaxLength(100)]
        public string Eposta { get; set; } = string.Empty;

        [Required, MaxLength(250)]
        public string Adres { get; set; } = string.Empty;

        public DateOnly DogumTarihi { get; set; }

        [Required, MaxLength(30)]
        public string EhliyetNo { get; set; } = string.Empty;

        [Required, MaxLength(10)]
        public string EhliyetSinifi { get; set; } = "B";

        public DateOnly EhliyetAlisTarihi { get; set; }
    }
}
