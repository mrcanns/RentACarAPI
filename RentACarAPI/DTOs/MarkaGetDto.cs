namespace RentACarAPI.DTOs
{
    public class MarkaGetDto
    {
        public int Id { get; set; }
        public string Ad { get; set; } = string.Empty;
        public string Kategori { get; set; } = string.Empty;
        public string? Ulke { get; set; }
        public int AracSayisi { get; set; }
    }
}
