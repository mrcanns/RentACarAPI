namespace RentACarAPI.DTOs
{
    public class AracGetDto
    {
        public int Id { get; set; }
        public string ModelAdi { get; set; } = string.Empty;
        public string Plaka { get; set; } = string.Empty;
        public int ModelYili { get; set; }
        public string Renk { get; set; } = string.Empty;
        public string YakitTipi { get; set; } = string.Empty;
        public string VitesTipi { get; set; } = string.Empty;
        public decimal GunlukUcret { get; set; }
        public decimal DepozitoUcreti { get; set; }
        public int Kilometre { get; set; }
        public bool MusaitMi { get; set; }
        public int MarkaId { get; set; }
        public string MarkaAdi { get; set; } = string.Empty;
        public string MarkaKategori { get; set; } = string.Empty;
    }
}
