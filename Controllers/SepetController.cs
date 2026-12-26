using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using WebApplication1.Models;
using WebApplication1.Utility;

namespace WebApplication1.Controllers
{
    public class SepetController : Controller
    {
        private readonly IKitapRepository _kitapRepository;
        private readonly UygulamaDbContext _context;
        private const string SepetKey = "Sepet";

        public SepetController(IKitapRepository kitapRepository, UygulamaDbContext context)
        {
            _kitapRepository = kitapRepository;
            _context = context;
        }

        private List<SepetItem> SepetiGetir()
        {
            var json = HttpContext.Session.GetString(SepetKey);
            if (string.IsNullOrEmpty(json))
            {
                return new List<SepetItem>();
            }
            return JsonSerializer.Deserialize<List<SepetItem>>(json) ?? new List<SepetItem>();
        }

        private void SepetiKaydet(List<SepetItem> sepet)
        {
            var json = JsonSerializer.Serialize(sepet);
            HttpContext.Session.SetString(SepetKey, json);
            HttpContext.Session.SetInt32("SepetAdet", sepet.Sum(x => x.Adet));
        }

        public IActionResult Index()
        {
            var sepet = SepetiGetir();
            ViewBag.GenelToplam = sepet.Sum(x => x.Toplam);
            return View(sepet);
        }

        public IActionResult Ekle(int id)
        {
            var kitap = _kitapRepository.Get(k => k.Id == id);
            if (kitap == null)
            {
                return NotFound();
            }

            var sepet = SepetiGetir();
            var mevcut = sepet.FirstOrDefault(x => x.KitapId == id);

            if (mevcut != null)
            {
                mevcut.Adet++;
            }
            else
            {
                sepet.Add(new SepetItem
                {
                    KitapId = kitap.Id,
                    KitapAdi = kitap.KitapAdi,
                    Yazar = kitap.Yazar,
                    Fiyat = kitap.Fiyat,
                    Adet = 1
                });
            }

            SepetiKaydet(sepet);
            TempData["basarili"] = $"{kitap.KitapAdi} sepete eklendi!";
            return RedirectToAction("Index");
        }

        public IActionResult Arttir(int id)
        {
            var sepet = SepetiGetir();
            var urun = sepet.FirstOrDefault(x => x.KitapId == id);
            if (urun != null)
            {
                urun.Adet++;
                SepetiKaydet(sepet);
            }
            return RedirectToAction("Index");
        }

        public IActionResult Azalt(int id)
        {
            var sepet = SepetiGetir();
            var urun = sepet.FirstOrDefault(x => x.KitapId == id);
            if (urun != null)
            {
                if (urun.Adet > 1)
                {
                    urun.Adet--;
                }
                else
                {
                    sepet.Remove(urun);
                }
                SepetiKaydet(sepet);
            }
            return RedirectToAction("Index");
        }

        public IActionResult Sil(int id)
        {
            var sepet = SepetiGetir();
            var urun = sepet.FirstOrDefault(x => x.KitapId == id);
            if (urun != null)
            {
                sepet.Remove(urun);
                SepetiKaydet(sepet);
            }
            return RedirectToAction("Index");
        }

        public IActionResult Temizle()
        {
            SepetiKaydet(new List<SepetItem>());
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult SatinAl(string adSoyad, string adres, string telefon)
        {
            var sepet = SepetiGetir();
            if (!sepet.Any())
            {
                return RedirectToAction("Index");
            }

            var siparis = new Siparis
            {
                SiparisKodu = "SP-" + new Random().Next(100000, 999999),
                AdSoyad = adSoyad,
                Telefon = telefon,
                Adres = adres,
                ToplamTutar = sepet.Sum(x => x.Toplam),
                SiparisTarihi = DateTime.Now,
                Detaylar = sepet.Select(item => new SiparisDetay
                {
                    KitapId = item.KitapId,
                    KitapAdi = item.KitapAdi,
                    BirimFiyat = item.Fiyat,
                    Adet = item.Adet
                }).ToList()
            };

            _context.Siparisler.Add(siparis);
            _context.SaveChanges();

            ViewBag.AdSoyad = siparis.AdSoyad;
            ViewBag.Adres = siparis.Adres;
            ViewBag.Telefon = siparis.Telefon;
            ViewBag.ToplamTutar = siparis.ToplamTutar;
            ViewBag.SiparisKodu = siparis.SiparisKodu;

            SepetiKaydet(new List<SepetItem>());
            return View("SiparisTamamlandi");
        }
    }
}