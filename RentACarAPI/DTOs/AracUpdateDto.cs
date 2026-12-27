using System.ComponentModel.DataAnnotations;

namespace RentACarAPI.DTOs
{
    public class AracUpdateDto
    {
        [Required, MaxLength(100)]
        public string ModelAdi { get; set; } = string.Empty;

        [Required, MaxLength(20)]
        public string Plaka { get; set; } = string.Empty;

        [Range(1950, 2100)]
        public int ModelYili { get; set; }

        [Required, MaxLength(30)]
        public string Renk { get; set; } = string.Empty;

        [Required, MaxLength(30)]
        public string YakitTipi { get; set; } = string.Empty;

        [Required, MaxLength(30)]
        public string VitesTipi { get; set; } = string.Empty;

        [Range(1, 1000000)]
        public decimal GunlukUcret { get; set; }

        [Range(0, 1000000)]
        public decimal DepozitoUcreti { get; set; }

        [Range(0, 2000000)]
        public int Kilometre { get; set; }

        public bool MusaitMi { get; set; } = true;

        [Range(1, int.MaxValue)]
        public int MarkaId { get; set; }
    }
}
