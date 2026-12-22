# Staj ve İş Başvuru Takip Sistemi

Nesne Tabanlı Programlama (2. Sınıf) dönem projesi kapsamında geliştirilen C# Windows Forms (.NET 10) uygulaması.

## Mimari ve Projeler
- **BasvuruTakip.Data:** Varlık sınıfları (`Firma`, `BasvuruKaydi`, `StajBasvurusu`, `IsBasvurusu`) ve SQLite için `BasvuruDbContext`.
- **BasvuruTakip.Services:** Başvuru işlemleri ve `AiAnalizServisi` (Gemini API entegrasyonu + yerel yedek analiz, Markdown temizliği).
- **BasvuruTakip.WinForms:** `Form1` üzerinde CRUD arayüzü (Ekle, Güncelle, Sil), firma seçimi, `DataGridView` listeleme, AI analiz paneli ve `NightInkGoldTheme`.

## Güvenlik ve Ortam Değişkenleri
- API anahtarları, veritabanı dosyaları (`basvurular.db`) ve `bin/`/`obj/` klasörleri `.gitignore` ile repoya eklenmez.
- Canlı yapay zeka analizi için `GEMINI_API_KEY` ortam değişkeni tanımlanır; tanımlı değilse yerel özet üretilir.

## Kurulum ve Çalıştırma
1. .NET 10 SDK ve Visual Studio 2026'nın kurulu olduğundan emin olun.
2. `StajIsBasvuruTakip.sln` çözümünü açıp derleyin (`Ctrl+Shift+B`).
3. `BasvuruTakip.WinForms` projesini çalıştırın (`F5`). İlk açılışta `%LocalApplicationData%\StajIsBasvuruTakip\basvurular.db` otomatik oluşturulur.
