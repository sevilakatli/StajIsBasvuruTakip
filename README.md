# Staj ve İş Başvuru Takip Sistemi

Nesne Tabanlı Programlama (2. Sınıf) dönem projesi kapsamında geliştirilen C# Windows Forms uygulaması.

## Mimari ve Projeler
- BasvuruTakip.Data: Temel varlıklar, kalıtım hiyerarşisi (BasvuruKaydi, StajBasvurusu, IsBasvurusu) ve durum geçiş kuralları.
- BasvuruTakip.Services: Başvuru iş kuralları (BasvuruServisi) ve yapay zeka analiz servisi (GeminiAiAnalizServisi).
- BasvuruTakip.WinForms: Gece Mürekkebi & Altın teması ve DevExpress arayüz katmanı.

## Güvenlik ve Ortam Değişkenleri
- API anahtarları ve bağlantı dizeleri repoya eklenmez (.gitignore ile korunur).
- Yapay zeka özelliği için GEMINI_API_KEY ortam değişkeni tanımlanır.

## Kurulum ve Çalıştırma (Salı Adımları)
1. Visual Studio 2026 ve DevExpress bileşenlerinin kurulu olduğundan emin olun.
2. Seçilen veritabanı (Access hariç) ve EF Core paketlerini yükleyin.
3. StajIsBasvuruTakip.sln çözümünü derleyip BasvuruTakip.WinForms projesini çalıştırın.
