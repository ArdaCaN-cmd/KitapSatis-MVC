using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Models
{
    public class Siparis
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string SiparisKodu { get; set; } = string.Empty;

        [Required]
        public string AdSoyad { get; set; } = string.Empty;

        [Required]
        public string Telefon { get; set; } = string.Empty;

        [Required]
        public string Adres { get; set; } = string.Empty;

        public double ToplamTutar { get; set; }

        public DateTime SiparisTarihi { get; set; } = DateTime.Now;

        public string Durum { get; set; } = "Sipariş Alındı";

        public List<SiparisDetay> Detaylar { get; set; } = new();
    }
}