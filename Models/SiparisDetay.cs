using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication1.Models
{
    public class SiparisDetay
    {
        [Key]
        public int Id { get; set; }

        public int SiparisId { get; set; }

        [ForeignKey("SiparisId")]
        public Siparis? Siparis { get; set; }

        public int KitapId { get; set; }
        public string KitapAdi { get; set; } = string.Empty;
        public double BirimFiyat { get; set; }
        public int Adet { get; set; }
    }
}