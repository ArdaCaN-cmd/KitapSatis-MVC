# Kitap Satış Web Uygulaması (ASP.NET Core MVC)

ASP.NET Core MVC, Entity Framework Core ve SQL Server (LocalDB) kullanılarak geliştirilmiş; misafir vitrini, kitap detay/sepet akışı, veritabanına kaydedilen sipariş sistemi ve Session tabanlı Admin paneli sunan kitap satış uygulaması.

## Öne Çıkan Özellikler

* **Rol ve Panel Ayrımı:**
  * **Misafir / Kullanıcı Paneli:** Ana sayfa vitrini, soldaki menüden türe göre filtreleme, ayrı **Kitaplar** listesi, kitap detay sayfası (`/Home/Detay/{id}`) ve sepet/satın alma akışı.
  * **Admin Paneli:** Ayrı `_AdminLayout.cshtml` düzeni, Session tabanlı giriş koruması (`/Admin/Giris`), **KitapTuru** ve **Kitap** için tam CRUD işlemleri, özet kartları ve son/tüm siparişlerin listelenmesi.
* **Sepet ve Kalıcı Sipariş Kaydı:**
  * Session üzerinde JSON serileştirme ile çalışan sepet (ekleme, adet artırma/azaltma, ürün kaldırma, sepeti temizleme).
  * Satın alma adımında `Siparis` ve `SiparisDetay` kayıtlarının SQL Server'a yazılması.
* **Arayüz:** Bootswatch **Pulse** teması ve responsive Bootstrap bileşenleri.

## Kullanılan Teknolojiler

* **Backend:** ASP.NET Core MVC, C#
* **Veri Erişimi:** Entity Framework Core, Repository Pattern (`IKitapRepository`, `IKitapTuruRepository`)
* **Veritabanı:** SQL Server LocalDB (`VTKitapSatisFinal`)
* **Oturum Yönetimi:** ASP.NET Core Session
* **Frontend:** Razor Views, Bootstrap, Bootswatch (Pulse)

## Veritabanı Tabloları

* `KitapTurleri` (`Id`, `Ad`)
* `Kitaplar` (`Id`, `KitapAdi`, `Tanim`, `Yazar`, `Fiyat`, `KitapTuruId`, `ResimUrl`)
* `Siparisler` (`Id`, `SiparisKodu`, `AdSoyad`, `Telefon`, `Adres`, `ToplamTutar`, `SiparisTarihi`)
* `SiparisDetaylari` (`Id`, `SiparisId`, `KitapId`, `KitapAdi`, `BirimFiyat`, `Adet`)

## Kurulum ve Çalıştırma

1. Repoyu klonla veya Visual Studio ile aç.
2. `appsettings.json` içindeki `DefaultConnection` bağlantı dizesinin kendi SQL Server / LocalDB ortamınla uyumlu olduğunu kontrol et.
3. Paket Yöneticisi Konsolu'nda veritabanını oluştur:
   ```powershell
   add-migration SiparisTablolariEkle
   update-database
   
##Demo Admin Bilgileri   

Giriş Adresi: /Admin/Giris (veya doğrudan /Admin)
Kullanıcı Adı: admin
Şifre: 1234
