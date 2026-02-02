using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Data.Entity; // Include için gerekli
using DBStok.Models.Entity;

namespace DBStok.Controllers
{
    public class UrunController : Controller
    {
        // GET: Urun
        StockDBEntities db = new StockDBEntities();// Veritabanı bağlantısı için DbContext nesnesi
                                                   // bu nesne aracılığıyla veritabanına erişim sağlanır
        public ActionResult Index()
        {
            var urunler = db.Urunler.Include(u => u.Kategori).ToList();// Veritabanından tüm ürünleri alıp listeye dönüştür
            return View(urunler);// Ürünler listesini view'a gönder
        }

        /// Yeni ürün ekleme formunu gösteren GET action method
        [HttpGet]
        public ActionResult YeniUrun()
        {
            var kategoriler = db.Kategori.Select(k => new SelectListItem
        {
            Text = k.KategoriAd,
            Value = k.KategoriID.ToString()
        })
        .ToList();

            ViewBag.Kategoriler = kategoriler;// Kategorileri ViewBag aracılığıyla view'a gönder
            // ViewBag, controller'dan view'a veri taşımak için kullanılan dinamik bir yapıdır
            // Yeni ürün ekleme view'ını aç
            return View();
        }


        /// POST: Urun/YeniUrun
        [HttpPost]

        public ActionResult YeniUrun(Urunler p)
        {
            // 1. Validasyon: Gelen veri geçerli mi? (Boş mu, hatalı mı?)
            if (!ModelState.IsValid)
            {
                return View("YeniUrun"); // Hata varsa formu tekrar göster.
            }

            // 2. Kayıt İşlemi
            db.Urunler.Add(p);
            db.SaveChanges();

            // 3. ÇÖZÜM: RedirectToAction Kullanımı
            // Kullanıcıyı 'Index' (Liste) sayfasına yönlendiriyoruz.
            // Artık F5'e basarsa sadece listeyi yeniler, kaydı değil.
            return RedirectToAction("Index");
        }

        [HttpGet]
        public ActionResult Guncelle()
        {
            var kategoriler = db.Kategori.Select(k => new SelectListItem
            {
                Text = k.KategoriAd,
                Value = k.KategoriID.ToString()
            })
        .ToList();

            ViewBag.Kategoriler = kategoriler;
            return View();
        }
        [HttpPost]

        public ActionResult Guncelle(int id)
        {
            var urun = db.Urunler.Find(id);
            if (urun == null)
            {
                return HttpNotFound();
            }

            urun.UrunAd = !string.IsNullOrEmpty(Request.Form["UrunAd"]) ? Request.Form["UrunAd"] : urun.UrunAd;
            urun.Marka = !string.IsNullOrEmpty(Request.Form["Marka"]) ? Request.Form["Marka"] : urun.Marka;
            urun.UrunKategori = !string.IsNullOrEmpty(Request.Form["UrunKategori"])
                ? Convert.ToInt32(Request.Form["UrunKategori"])
                : urun.UrunKategori;
            urun.Fiyat = !string.IsNullOrEmpty(Request.Form["Fiyat"])
                ? Convert.ToDecimal(Request.Form["Fiyat"])
                : urun.Fiyat;
            urun.Stok = !string.IsNullOrEmpty(Request.Form["Stok"])
                ? Convert.ToByte(Request.Form["Stok"])
                : urun.Stok;

            db.SaveChanges();
            return RedirectToAction("Index");
        }

        public ActionResult Sil(int id)
        {
            // Belirtilen ID'ye sahip kategoriyi veritabanından bul
            var urun = db.Urunler.Find(id);

            // Kategoriyi veritabanından sil
            db.Urunler.Remove(urun);

            // Veritabanındaki değişiklikleri kaydet
            db.SaveChanges();

            // Kategori listesine yönlendir
            return RedirectToAction("Index");
        }
    }
}