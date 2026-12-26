using Microsoft.AspNetCore.Mvc;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    public class HomeController : Controller
    {
        private readonly IKitapRepository _kitapRepository;
        private readonly IKitapTuruRepository _kitapTuruRepository;

        public HomeController(IKitapRepository kitapRepository, IKitapTuruRepository kitapTuruRepository)
        {
            _kitapRepository = kitapRepository;
            _kitapTuruRepository = kitapTuruRepository;
        }

        public IActionResult Index(int? turId)
        {
            var turler = _kitapTuruRepository.GetAll().ToList();
            var kitaplar = _kitapRepository.GetAll().ToList();

            if (turId.HasValue && turId.Value > 0)
            {
                kitaplar = kitaplar.Where(k => k.KitapTuruId == turId.Value).ToList();
                ViewBag.SeciliTur = turler.FirstOrDefault(t => t.Id == turId.Value);
            }

            ViewBag.KitapTurleri = turler;
            ViewBag.SeciliTurId = turId;
            ViewBag.KitapSayisi = kitaplar.Count;
            return View(kitaplar);
        }

        public IActionResult Detay(int? id)
        {
            if (id == null || id == 0)
            {
                return NotFound();
            }

            Kitap? kitap = _kitapRepository.Get(k => k.Id == id);
            if (kitap == null)
            {
                return NotFound();
            }

            KitapTuru? tur = _kitapTuruRepository.Get(t => t.Id == kitap.KitapTuruId);
            ViewBag.KitapTuruAdi = tur?.Ad ?? kitap.KitapTuruId.ToString();
            return View(kitap);
        }

        public IActionResult Kitaplar(int? turId)
        {
            var turler = _kitapTuruRepository.GetAll().ToList();
            var kitaplar = _kitapRepository.GetAll().ToList();

            if (turId.HasValue && turId.Value > 0)
            {
                kitaplar = kitaplar.Where(k => k.KitapTuruId == turId.Value).ToList();
                ViewBag.SeciliTur = turler.FirstOrDefault(t => t.Id == turId.Value);
            }

            ViewBag.KitapTurleri = turler;
            ViewBag.KitapTuruAdlari = turler.ToDictionary(k => k.Id, k => k.Ad);
            ViewBag.SeciliTurId = turId;
            return View(kitaplar);
        }

        public IActionResult Privacy()
        {
            return View();
        }
    }
}