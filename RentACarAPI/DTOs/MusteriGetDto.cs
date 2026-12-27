namespace RentACarAPI.DTOs
{
    public class MusteriGetDto
    {
        public int Id { get; set; }
        public string TcKimlikNo { get; set; } = string.Empty;
        public string Ad { get; set; } = string.Empty;
        public string Soyad { get; set; } = string.Empty;
        public string Telefon { get; set; } = string.Empty;
        public string Eposta { get; set; } = string.Empty;
        public string Adres { get; set; } = string.Empty;
        public DateOnly DogumTarihi { get; set; }
        public string EhliyetNo { get; set; } = string.Empty;
        public string EhliyetSinifi { get; set; } = string.Empty;
        public DateOnly EhliyetAlisTarihi { get; set; }
        public int ToplamKiralamaSayisi { get; set; }
    }
}
