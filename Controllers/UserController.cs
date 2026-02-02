using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using DBStok.Models.Entity;
using Microsoft.Ajax.Utilities;
using System.Data.Entity; // Include için gerekli

namespace DBStok.Controllers
{
    public class UserController : Controller
    {

        StockDBEntities db = new StockDBEntities();

        // GET: User
        public ActionResult Index()
        {
            var urunler = db.Urunler.Include(u => u.Kategori).ToList();// Veritabanından tüm ürünleri alıp listeye dönüştür
            ViewBag.Satıslar = db.Satislar.ToList();
            return View(urunler);// Ürünler listesini view'a gönder
            
        }
        public ActionResult SatınAl(int id)
        {
            try
            {
                // 1. Ürünü veritabanından bul
                var urun = db.Urunler.Find(id);
                
                // 2. Guard Clause: Ürün veritabanında var mı?
                if (urun == null)
                {
                    // Loglama yapılabilir: Logger.LogWarning($"Ürün bulunamadı ID: {id}");
                    return HttpNotFound("Aradığınız ürün bulunamadı.");
                }

                // 3. Business Logic: Stokta ürün var mı?
                if (urun.Stok <= 0)
                {
                    // Kullanıcıya hata mesajı göstermek için TempData kullanılabilir
                    TempData["Hata"] = "Üzgünüz, bu ürün stokta kalmadı.";
                    return RedirectToAction("Index");
                }

                // 4. Stok düşme işlemi
                urun.Stok -= 1;

                // Alternatif olarak, Satislar tablosuna yeni bir kayıt eklenebilir
                var satis = new Satislar
                {
                    UrunID = urun.UrunID,
                   Adet = 1,
                    Fiyat = urun.Fiyat ?? 0 // Fiyat null ise 0 olarak ayarla
                };

                db.Satislar.Add(satis);

                




                // 5. Değişiklikleri veritabanına kaydet (COMMIT)
                db.SaveChanges();

                TempData["Basarili"] = "Satın alma işlemi başarıyla gerçekleşti.";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                // 6. Hata Yönetimi: Beklenmedik bir veritabanı hatası oluşursa
                // Logger.LogError(ex, "Satın alma sırasında hata oluştu.");
                TempData["Hata"] = "Bir hata oluştu, lütfen daha sonra tekrar deneyiniz.";
                return RedirectToAction("Index");
            }
        }

        public ActionResult İade(int id)
        {
            try
            {
                var satis = db.Satislar.Find(id);
                if (satis == null)
                {
                    return HttpNotFound("İade edilecek satış bulunamadı.");
                }
                var urun = db.Urunler.Find(satis.UrunID);
                if (urun != null)
                {
                    urun.Stok += 1;
                }
                db.Satislar.Remove(satis);
                db.SaveChanges();
                TempData["Basarili"] = "İade işlemi başarıyla gerçekleşti.";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                TempData["Hata"] = "Bir hata oluştu, lütfen daha sonra tekrar deneyiniz.";
                return RedirectToAction("Index");
            }
        }
    }
}