using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication1.Models
{
    public class Kitap
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [DisplayName("Kitap Adı")]
        public string KitapAdi { get; set; } = string.Empty;

        [DisplayName("Tanım")]
        public string Tanim { get; set; } = string.Empty;

        [Required]
        [DisplayName("Yazar")]
        public string Yazar { get; set; } = string.Empty;

        [Required]
        [Range(10, 5000)]
        [DisplayName("Fiyat")]
        public double Fiyat { get; set; }

        [DisplayName("Kitap Türü")]
        public int KitapTuruId { get; set; }

        [ForeignKey("KitapTuruId")]
        public KitapTuru? KitapTuru { get; set; }

        public string ResimUrl { get; set; } = string.Empty;
    }
}