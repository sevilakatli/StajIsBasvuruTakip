# Staj ve İş Başvuru Takip Sistemi

Katmanlı C# Windows Forms (.NET 10) masaüstü uygulaması; staj ve iş başvurularını firma, pozisyon, durum, tarih ve staj günü bazında takip eder.

## Geliştiren ve Depo
- **Geliştiren:** 260541115 - Nesibe Sevil AKATLI
- **Ders:** YMH219 – Nesne Tabanlı Programlama
- **GitHub:** https://github.com/sevilakatli/StajIsBasvuruTakip
- **Teslim Raporu:** `rapor.pdf`

## Katmanlı Mimari
- `BasvuruTakip.Data`: Entity Framework Core ve SQLite veri erişimi, TPH kalıtım eşlemesi ve başlangıç verileri (seed).
- `BasvuruTakip.Services`: Başvuru iş kuralları ve Gemini API / yerel yedek (fallback) analiz servisi.
- `BasvuruTakip.WinForms`: Ana ekran (`Form1`), CRUD işlemleri, listeleme ve koyu/altın arayüz teması.
- `StajIsBasvuruTakip.slnx`: Çözüm dosyası.

## Kullanılan Teknolojiler
- **Dil / Platform:** C# (.NET 10), Windows Forms
- **Arayüz Bileşenleri:** DevExpress WinForms (kontroller ve tema desteği)
- **Veri Katmanı:** Entity Framework Core, SQLite
- **Analiz:** Gemini API (API anahtarı yoksa çökmeden yerel yedek mesaja düşer)
- **Sürüm Kontrolü:** Git / GitHub

## Veritabanı Tasarımı (ER / TPH)
- **Firma (1:N):** `Id`, `Ad`, `Sektor`, `Sehir`
- **BasvuruKaydi (TPH Temel):** `Id`, `FirmaId` (FK), `Pozisyon`, `Durum`, `BasvuruTarihi`, `Discriminator`
- **StajBasvurusu (TPH Alt Tür):** `ZorunluIsGunu`
- **IsBasvurusu (TPH Alt Tür):** İş başvurusuna özgü kayıt ayrımı

## Kurulum ve Doğrulama
1. Çözümü Visual Studio / `.NET 10` ile derleyin ve çalıştırın.
2. İlk açılışta `LocalAppData` altında `basvurular` (SQLite) veritabanı ile `basvurular.db-wal` / `basvurular.db-shm` dosyalarının oluştuğunu doğrulayın.
3. API anahtarlarını kaynak koda yazmayın; gizli dosyalar `.gitignore` ile korunur.

## Ekran Görüntüleri
- **Ana Uygulama Ekranı (`Form1`):**
  ![Uygulama Ekranı](proje1.png)
- **Veritabanı / `LocalAppData` Doğrulama:**
  ![Veritabanı Dosyaları](proje2.png)
