using Microsoft.AspNetCore.Mvc;
using Code_First_Ara_Odev.Models;

namespace Code_First_Ara_Odev.Controllers
{
    public class UyeController : Controller
    {
        private readonly UyeContext _context;

        public UyeController(UyeContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var uyeler = _context.Uyeler.ToList();
            return View(uyeler);
        }

        [HttpGet]
        public IActionResult Ekle()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Ekle(Uye uye)
        {
            if (ModelState.IsValid)
            {
                uye.KayitTarihi = DateTime.Now;

                _context.Uyeler.Add(uye);
                _context.SaveChanges();

                return RedirectToAction("Index");
            }

            return View(uye);
        }
    }
}