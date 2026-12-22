using BasvuruTakip.Data;
using BasvuruTakip.Services;

namespace BasvuruTakip.WinForms;

public partial class Form1 : Form
{
    private readonly IBasvuruServisi _basvuruServisi = new BasvuruServisi();
    private readonly AiAnalizServisi _aiAnalizServisi = new();

    private readonly DataGridView _dgvBasvurular = new();
    private readonly Button _btnAnalizEt = new();
    private readonly TextBox _txtAnalizSonuc = new();

    public Form1()
    {
        InitializeComponent();
        NightInkGoldTheme.ApplyToForm(this);
        KontrolleriKur();

        SeedBaslangicVerileri();
        Listele();
    }

    private void KontrolleriKur()
    {
        _dgvBasvurular.Dock = DockStyle.Top;
        _dgvBasvurular.Height = 220;
        _dgvBasvurular.ReadOnly = true;
        _dgvBasvurular.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        _dgvBasvurular.MultiSelect = false;
        _dgvBasvurular.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

        _btnAnalizEt.Text = "Seçili Başvuruyu Analiz Et";
        _btnAnalizEt.Dock = DockStyle.Top;
        _btnAnalizEt.Height = 38;
        _btnAnalizEt.Click += BtnAnalizEt_Click;

        _txtAnalizSonuc.Dock = DockStyle.Fill;
        _txtAnalizSonuc.Multiline = true;
        _txtAnalizSonuc.ReadOnly = true;
        _txtAnalizSonuc.ScrollBars = ScrollBars.Vertical;

        Controls.Add(_txtAnalizSonuc);
        Controls.Add(_btnAnalizEt);
        Controls.Add(_dgvBasvurular);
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
        _dgvBasvurular.DataSource = kayitlar;
    }

    private async void BtnAnalizEt_Click(object? sender, EventArgs e)
    {
        if (_dgvBasvurular.CurrentRow?.DataBoundItem is not BasvuruKaydi secili)
        {
            MessageBox.Show("Lütfen listeden bir başvuru seç.", "Uyarı");
            return;
        }

        _btnAnalizEt.Enabled = false;
        try
        {
            using var db = new BasvuruDbContext();
            var firma = db.Firmalar.FirstOrDefault(f => f.Id == secili.FirmaId);
            int? zorunluGun = secili is StajBasvurusu staj ? staj.ZorunluIsGunu : null;

            _txtAnalizSonuc.Text = await _aiAnalizServisi.BasvuruAnalizEtAsync(
                firmaAdi: firma?.Ad ?? "Bilinmeyen Firma",
                sektor: firma?.Sektor ?? "Genel",
                sehir: firma?.Sehir ?? "Belirtilmemiş",
                pozisyon: secili.Pozisyon,
                zorunluIsGunu: zorunluGun);
        }
        finally
        {
            _btnAnalizEt.Enabled = true;
        }
    }
}