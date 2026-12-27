namespace RentACarAPI.DTOs
{
    public class KiralamaGetDto
    {
        public int Id { get; set; }
        public int AracId { get; set; }
        public string AracPlaka { get; set; } = string.Empty;
        public string AracModel { get; set; } = string.Empty;
        public string MarkaAdi { get; set; } = string.Empty;
        public int MusteriId { get; set; }
        public string MusteriAdSoyad { get; set; } = string.Empty;
        public string MusteriTcKimlikNo { get; set; } = string.Empty;
        public string MusteriEhliyetNo { get; set; } = string.Empty;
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
        public bool DepozitoAlindiMi { get; set; }
        public string Durum { get; set; } = string.Empty;
        public string? Notlar { get; set; }
    }
}
