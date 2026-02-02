using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using DBStok.Models.Entity;

namespace DBStok.Controllers
{
    public class MusteriController : Controller
    {
        // GET: Musteri
        StockDBEntities db = new StockDBEntities();
        public ActionResult Musteri()
        { var musteriler = db.Musteri.ToList();
            return View(musteriler);
        }

        /// Yeni müşteri ekleme formunu gösteren GET action method
        [HttpGet]
        public ActionResult YeniMusteri()
        {
          
            return View();
        }


      
        [HttpPost]

        public ActionResult YeniMusteri(Musteri p)
        {
            // 1. Validasyon: Gelen veri geçerli mi? (Boş mu, hatalı mı?)
            if (!ModelState.IsValid)
            {
                return View("YenMusteri"); // Hata varsa formu tekrar göster.
            }

            // 2. Kayıt İşlemi
            db.Musteri.Add(p);
            db.SaveChanges();

            // 3. ÇÖZÜM: RedirectToAction Kullanımı
            // Kullanıcıyı 'Index' (Liste) sayfasına yönlendiriyoruz.
            // Artık F5'e basarsa sadece listeyi yeniler, kaydı değil.
            return RedirectToAction("Musteri");
        }

        [HttpGet]
        public ActionResult Guncelle()
        {

            return View() ;

        }

        [HttpPost]

        public ActionResult Guncelle(int id)
        {

            var musteri  = db.Musteri.Find(id);
            if (musteri == null)
            {
                // Hata yönetimi: Kategori bulunamadı
                return HttpNotFound();
            }
            // Kategori adını formdan gelen yeni değerle güncelle
            musteri.MusteriAd = Request.Form["MusteriAd"];
            musteri.MusteriSoyad = Request.Form["MusteriSoyad"];

            // Veritabanındaki değişiklikleri kaydet
            db.SaveChanges();

            // Kategori bilgilerini güncelleme view'ına gönder
            return RedirectToAction("Musteri");
        }











        public ActionResult Sil(int id)
        {
            // Belirtilen ID'ye sahip kategoriyi veritabanından bul
            var musteri = db.Musteri.Find(id);
            // Kategoriyi veritabanından sil
            db.Musteri.Remove(musteri);
            // Veritabanındaki değişiklikleri kaydet
            db.SaveChanges();
            // Kullanıcıyı 'Index' (Liste) sayfasına yönlendir
            return RedirectToAction("Musteri");
        }
    }
}