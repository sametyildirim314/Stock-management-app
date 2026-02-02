using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using DBStok.Models.Entity;

namespace DBStok.Controllers
{
   
    // Kategori yönetim işlemlerini gerçekleştiren controller
    // Kategorileri listeleme, ekleme gibi işlemleri yönetir
    
    public class KategoriController : Controller
    {
        // Veritabanı bağlantısı için DbContext nesnesi
        // StockDBEntities, Entity Framework aracılığıyla veritabanına erişim sağlar
        StockDBEntities db = new StockDBEntities();

        /// Tüm kategorileri listeleyen action method
        /// GET isteği ile çağrılır ve kategorilerin listesini Index.cshtml view'ına gönderir
       
       
        public ActionResult Index()
        {
            // Veritabanından tüm kategorileri alıp listeye dönüştür
            var kategoriler = db.Kategori.ToList();
            
            // Kategoriler listesini view'a gönder
            return View(kategoriler);
        }

        
        /// Yeni kategori ekleme formunu gösteren GET action method
        /// Sayfaya ilk kez erişildiğinde boş form döner
      
       
        [HttpGet]
        public ActionResult YeniKategori()
        {
            // Yeni kategori ekleme view'ını aç
            return View();
        }

        
       
        [HttpPost]
       
        public ActionResult YeniKategori(Kategori p)
        {
            // 1. Validasyon: Gelen veri geçerli mi? (Boş mu, hatalı mı?)
            if (!ModelState.IsValid)
            {
                return View("YeniKategori"); // Hata varsa formu tekrar göster.
            }

            // 2. Kayıt İşlemi
            db.Kategori.Add(p);
            db.SaveChanges();

            // 3. ÇÖZÜM: RedirectToAction Kullanımı
            // Kullanıcıyı 'Index' (Liste) sayfasına yönlendiriyoruz.
            // Artık F5'e basarsa sadece listeyi yeniler, kaydı değil.
            return RedirectToAction("Index");
        }

        public ActionResult Sil(int id)
        {
            // Belirtilen ID'ye sahip kategoriyi veritabanından bul
            var kategori = db.Kategori.Find(id);
            
            // Kategoriyi veritabanından sil
            db.Kategori.Remove(kategori);
            
            // Veritabanındaki değişiklikleri kaydet
            db.SaveChanges();
            
            // Kategori listesine yönlendir
            return RedirectToAction("Index");
        }

        [HttpGet]
        public ActionResult KtgGüncelle()
        {
            return View();
        }
        [HttpPost]

        public ActionResult KtgGüncelle(int id)
        {
            // Belirtilen ID'ye sahip kategoriyi veritabanından bul
            // Kategori aslında bir nesne örneğin kategori = {KategoriID=1, KategoriAd="Bilgisayar"}
            var kategori = db.Kategori.Find(id);
            if (kategori == null)
        {
        // Hata yönetimi: Kategori bulunamadı
         return HttpNotFound();
        }
            // Kategori adını formdan gelen yeni değerle güncelle
            kategori.KategoriAd = Request.Form["KategoriAd"];
         
            // Veritabanındaki değişiklikleri kaydet
            db.SaveChanges();

            // Kategori bilgilerini güncelleme view'ına gönder
            return RedirectToAction("Index");
        }
    }
}