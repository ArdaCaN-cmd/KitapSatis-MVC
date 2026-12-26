namespace WebApplication1.Models
{
    public class SepetItem
    {
        public int KitapId { get; set; }
        public string KitapAdi { get; set; } = string.Empty;
        public string Yazar { get; set; } = string.Empty;
        public double Fiyat { get; set; }
        public int Adet { get; set; } = 1;
        public double Toplam => Fiyat * Adet;
    }
}