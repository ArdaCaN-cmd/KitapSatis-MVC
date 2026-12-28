using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Models;
using WebApplication1.Utility;

namespace WebApplication1.Controllers
{
    public class AdminController : Controller
    {
        private readonly IKitapRepository _kitapRepository;
        private readonly IKitapTuruRepository _kitapTuruRepository;
        private readonly UygulamaDbContext _context;

        private const string AdminKullaniciAdi = "admin";
        private const string AdminSifre = "1234";

        public AdminController(
            IKitapRepository kitapRepository,
            IKitapTuruRepository kitapTuruRepository,
            UygulamaDbContext context)
        {
            _kitapRepository = kitapRepository;
            _kitapTuruRepository = kitapTuruRepository;
            _context = context;
        }

        public IActionResult Giris()
        {
            if (HttpContext.Session.GetString("AdminGiris") == "true")
            {
                return RedirectToAction("Index");
            }
            return View();
        }

        [HttpPost]
        public IActionResult Giris(string kullaniciAdi, string sifre)
        {
            if (kullaniciAdi == AdminKullaniciAdi && sifre == AdminSifre)
            {
                HttpContext.Session.SetString("AdminGiris", "true");
                return RedirectToAction("Index");
            }

            ViewBag.Hata = "Kullanıcı adı veya şifre hatalı!";
            return View();
        }

        public IActionResult Cikis()
        {
            HttpContext.Session.Remove("AdminGiris");
            return RedirectToAction("Giris");
        }

        public IActionResult Index()
        {
            if (HttpContext.Session.GetString("AdminGiris") != "true")
            {
                return RedirectToAction("Giris");
            }

            var siparisler = _context.Siparisler
                .Include(s => s.Detaylar)
                .OrderByDescending(s => s.SiparisTarihi)
                .ToList();

            ViewBag.KitapSayisi = _kitapRepository.GetAll().Count();
            ViewBag.TurSayisi = _kitapTuruRepository.GetAll().Count();
            ViewBag.SiparisSayisi = siparisler.Count;
            return View(siparisler);
        }

        public IActionResult Siparisler()
        {
            if (HttpContext.Session.GetString("AdminGiris") != "true")
            {
                return RedirectToAction("Giris");
            }

            var siparisler = _context.Siparisler
                .Include(s => s.Detaylar)
                .OrderByDescending(s => s.SiparisTarihi)
                .ToList();

            return View(siparisler);
        }

        [HttpPost]
        public IActionResult SiparisDurumGuncelle(int id, string durum)
        {
            if (HttpContext.Session.GetString("AdminGiris") != "true")
            {
                return RedirectToAction("Giris");
            }

            var siparis = _context.Siparisler.Find(id);
            if (siparis == null)
            {
                return NotFound();
            }

            siparis.Durum = durum;
            _context.SaveChanges();

            TempData["basarili"] = $"{siparis.SiparisKodu} numaralı siparişin durumu '{durum}' olarak güncellendi.";
            return RedirectToAction("Siparisler");
        }

        [HttpPost]
        public IActionResult SiparisSil(int id)
        {
            if (HttpContext.Session.GetString("AdminGiris") != "true")
            {
                return RedirectToAction("Giris");
            }

            var siparis = _context.Siparisler
                .Include(s => s.Detaylar)
                .FirstOrDefault(s => s.Id == id);

            if (siparis == null)
            {
                return NotFound();
            }

            _context.SiparisDetaylari.RemoveRange(siparis.Detaylar);
            _context.Siparisler.Remove(siparis);
            _context.SaveChanges();

            TempData["basarili"] = $"{siparis.SiparisKodu} numaralı sipariş silindi.";
            return RedirectToAction("Siparisler");
        }
    }
}