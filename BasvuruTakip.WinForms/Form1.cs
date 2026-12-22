using BasvuruTakip.Data;
using BasvuruTakip.Services;

namespace BasvuruTakip.WinForms;

public partial class Form1 : Form
{
    private readonly IBasvuruServisi _basvuruServisi = new BasvuruServisi();

    public Form1()
    {
        InitializeComponent();
        NightInkGoldTheme.ApplyToForm(this);

        SeedBaslangicVerileri();
        Listele();
    }

    private void SeedBaslangicVerileri()
    {
        using var db = new BasvuruDbContext();
        db.Database.EnsureCreated();

        var firma = db.Firmalar.FirstOrDefault();
        if (firma is null)
        {
            firma = new Firma
            {
                Ad = "Örnek Teknoloji A.Ş.",
                Sektor = "Yazılım",
                Sehir = "Elazığ"
            };
            db.Firmalar.Add(firma);
            db.SaveChanges();
        }

        if (!db.Basvurular.Any())
        {
            _basvuruServisi.Ekle(new StajBasvurusu
            {
                FirmaId = firma.Id,
                Pozisyon = "Yazılım Geliştirme Stajyeri",
                ZorunluIsGunu = 20
            });
        }
    }

    private void Listele()
    {
        var kayitlar = _basvuruServisi.Listele();

        // Tasarımda DataGridView varsa bağlamak için (adını kendi kontrolüne göre uyarla):
        // dgvBasvurular.DataSource = kayitlar;
        _ = kayitlar;
    }
}