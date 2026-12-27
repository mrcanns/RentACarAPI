using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RentACarAPI.Models
{
    [Table("Markalar")]
    public class Marka
    {
        [Key]
        public int Id { get; set; }

        [Required, MaxLength(100)]
        public string Ad { get; set; } = string.Empty;

        [Required, MaxLength(50)]
        public string Kategori { get; set; } = string.Empty;

        [MaxLength(100)]
        public string? Ulke { get; set; }

        public bool AktifMi { get; set; } = true;

        public List<Arac> Araclar { get; set; } = new();
    }
}
