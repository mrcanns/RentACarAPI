using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RentACarAPI.Models
{
    [Table("Araclar")]
    public class Arac
    {
        [Key]
        public int Id { get; set; }

        [Required, MaxLength(100)]
        public string ModelAdi { get; set; } = string.Empty;

        [Required, MaxLength(20)]
        public string Plaka { get; set; } = string.Empty;

        public int ModelYili { get; set; }

        [Required, MaxLength(30)]
        public string Renk { get; set; } = string.Empty;

        [Required, MaxLength(30)]
        public string YakitTipi { get; set; } = string.Empty;

        [Required, MaxLength(30)]
        public string VitesTipi { get; set; } = string.Empty;

        public decimal GunlukUcret { get; set; }

        public decimal DepozitoUcreti { get; set; }

        public int Kilometre { get; set; }

        public bool MusaitMi { get; set; } = true;

        public bool AktifMi { get; set; } = true;

        public int MarkaId { get; set; }
        public Marka Marka { get; set; } = null!;

        public List<Kiralama> Kiralamalar { get; set; } = new();
    }
}
