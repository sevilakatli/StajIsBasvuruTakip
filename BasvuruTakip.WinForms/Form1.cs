using BasvuruTakip.Data;
using BasvuruTakip.Services;
using Microsoft.EntityFrameworkCore;

namespace BasvuruTakip.WinForms;

public partial class Form1 : Form
{
    private readonly AiAnalizServisi _aiAnalizServisi = new();

    private readonly Panel _pnlForm = new();
    private readonly ComboBox _cmbFirma = new();
    private readonly ComboBox _cmbTur = new();
    private readonly TextBox _txtPozisyon = new();
    private readonly NumericUpDown _numGun = new();

    private readonly Button _btnEkle = new();
    private readonly Button _btnGuncelle = new();
    private readonly Button _btnSil = new();
    private readonly Button _btnAnalizEt = new();

    private readonly DataGridView _dgvBasvurular = new();
    private readonly TextBox _txtAnalizSonuc = new();

    private int? _seciliId;

    public Form1()
    {
        InitializeComponent();
        KontrolleriKur();
        NightInkGoldTheme.ApplyToForm(this);
        TemaUyumunuSabitle();

        SeedBaslangicVerileri();
        FirmalariYukle();
        Listele();
    }

    private void KontrolleriKur()
    {
        _pnlForm.Dock = DockStyle.Top;
        _pnlForm.Height = 104;
        _pnlForm.Padding = new Padding(8);

        var lblFirma = new Label { Text = "Firma:", Left = 8, Top = 12, Width = 55 };
        _cmbFirma.Left = 65; _cmbFirma.Top = 8; _cmbFirma.Width = 210; _cmbFirma.DropDownStyle = ComboBoxStyle.DropDownList;

        var lblTur = new Label { Text = "Tür:", Left = 288, Top = 12, Width = 35 };
        _cmbTur.Left = 325; _cmbTur.Top = 8; _cmbTur.Width = 110; _cmbTur.DropDownStyle = ComboBoxStyle.DropDownList;
        _cmbTur.Items.AddRange(["Staj", "İş"]);
        _cmbTur.SelectedIndex = 0;

        var lblPoz = new Label { Text = "Pozisyon:", Left = 448, Top = 12, Width = 65 };
        _txtPozisyon.Left = 515; _txtPozisyon.Top = 8; _txtPozisyon.Width = 250;

        var lblGun = new Label { Text = "Gün:", Left = 778, Top = 12, Width = 35 };
        _numGun.Left = 815; _numGun.Top = 8; _numGun.Width = 65; _numGun.Minimum = 0; _numGun.Maximum = 365; _numGun.Value = 20;

        _btnEkle.Text = "Ekle"; _btnEkle.Left = 65; _btnEkle.Top = 46; _btnEkle.Width = 90; _btnEkle.Height = 32;
        _btnEkle.Click += BtnEkle_Click;

        _btnGuncelle.Text = "Güncelle"; _btnGuncelle.Left = 165; _btnGuncelle.Top = 46; _btnGuncelle.Width = 100; _btnGuncelle.Height = 32;
        _btnGuncelle.Click += BtnGuncelle_Click;

        _btnSil.Text = "Sil"; _btnSil.Left = 275; _btnSil.Top = 46; _btnSil.Width = 85; _btnSil.Height = 32;
        _btnSil.Click += BtnSil_Click;

        _btnAnalizEt.Text = "Seçili Başvuruyu Analiz Et"; _btnAnalizEt.Left = 370; _btnAnalizEt.Top = 46; _btnAnalizEt.Width = 230; _btnAnalizEt.Height = 32;
        _btnAnalizEt.Click += BtnAnalizEt_Click;

        _pnlForm.Controls.AddRange([
            lblFirma, _cmbFirma, lblTur, _cmbTur, lblPoz, _txtPozisyon, lblGun, _numGun,
            _btnEkle, _btnGuncelle, _btnSil, _btnAnalizEt
        ]);

        _dgvBasvurular.Dock = DockStyle.Top;
        _dgvBasvurular.Height = 230;
        _dgvBasvurular.ReadOnly = true;
        _dgvBasvurular.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        _dgvBasvurular.MultiSelect = false;
        _dgvBasvurular.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        _dgvBasvurular.SelectionChanged += DgvBasvurular_SelectionChanged;

        _txtAnalizSonuc.Dock = DockStyle.Fill;
        _txtAnalizSonuc.Multiline = true;
        _txtAnalizSonuc.ReadOnly = true;
        _txtAnalizSonuc.ScrollBars = ScrollBars.Vertical;

        Controls.Add(_txtAnalizSonuc);
        Controls.Add(_dgvBasvurular);
        Controls.Add(_pnlForm);
    }

    private void TemaUyumunuSabitle()
    {
        _dgvBasvurular.EnableHeadersVisualStyles = false;
        _dgvBasvurular.BackgroundColor = Color.FromArgb(24, 24, 28);
        _dgvBasvurular.DefaultCellStyle.BackColor = Color.FromArgb(30, 30, 36);
        _dgvBasvurular.DefaultCellStyle.ForeColor = Color.Gainsboro;
        _dgvBasvurular.DefaultCellStyle.SelectionBackColor = Color.FromArgb(180, 140, 50);
        _dgvBasvurular.DefaultCellStyle.SelectionForeColor = Color.Black;
        _dgvBasvurular.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(40, 40, 48);
        _dgvBasvurular.ColumnHeadersDefaultCellStyle.ForeColor = Color.Gold;

        _txtAnalizSonuc.BackColor = Color.FromArgb(24, 24, 28);
        _txtAnalizSonuc.ForeColor = Color.Gainsboro;
    }

    private void SeedBaslangicVerileri()
    {
        using var db = new BasvuruDbContext();
        db.Database.EnsureCreated();

        var firma = db.Firmalar.FirstOrDefault(f => f.Ad == "Örnek Teknoloji A.Ş.")
                    ?? db.Firmalar.FirstOrDefault();

        if (firma is null)
        {
            firma = new Firma { Ad = "Örnek Teknoloji A.Ş.", Sektor = "Yazılım", Sehir = "Elazığ" };
            db.Firmalar.Add(firma);
            db.SaveChanges();
        }

        if (!db.Basvurular.Any())
        {
            var staj = new StajBasvurusu
            {
                FirmaId = firma.Id,
                Pozisyon = "Yazılım Geliştirme Stajyeri",
                ZorunluIsGunu = 20
            };
            db.Basvurular.Add(staj);
            db.SaveChanges();
        }
    }

    private void FirmalariYukle()
    {
        using var db = new BasvuruDbContext();
        var firmalar = db.Firmalar.OrderBy(f => f.Ad).ToList();
        _cmbFirma.DisplayMember = nameof(Firma.Ad);
        _cmbFirma.ValueMember = nameof(Firma.Id);
        _cmbFirma.DataSource = firmalar;
    }

    private void Listele()
    {
        using var db = new BasvuruDbContext();
        var kayitlar = db.Basvurular
    .Include(b => b.Firma)
    .OrderByDescending(b => b.Id)
    .AsEnumerable()
    .Where(b => b is StajBasvurusu || b is IsBasvurusu)
    .ToList();

        var liste = kayitlar.Select(b =>
        {
            var staj = b as StajBasvurusu;
            return new
            {
                b.Id,
                Tur = staj is not null ? "Staj" : "İş",
                Firma = b.Firma != null ? b.Firma.Ad : "Bilinmiyor",
                b.Pozisyon,
                b.Durum,
                ZorunluGun = staj is not null ? (int?)staj.ZorunluIsGunu : null,
                b.BasvuruTarihi
            };
        }).ToList();

        _dgvBasvurular.DataSource = liste;
        if (_dgvBasvurular.Columns["Id"] is { } colId)
            colId.Visible = false;
    }

    private void DgvBasvurular_SelectionChanged(object? sender, EventArgs e)
    {
        if (_dgvBasvurular.CurrentRow is null || _dgvBasvurular.CurrentRow.Cells["Id"].Value is null)
            return;

        var row = _dgvBasvurular.CurrentRow;
        _seciliId = Convert.ToInt32(row.Cells["Id"].Value);
        _txtPozisyon.Text = row.Cells["Pozisyon"].Value?.ToString() ?? string.Empty;
        _cmbTur.Text = row.Cells["Tur"].Value?.ToString() ?? "Staj";

        if (row.Cells["ZorunluGun"].Value is int gun)
            _numGun.Value = Math.Clamp(gun, _numGun.Minimum, _numGun.Maximum);

        using var db = new BasvuruDbContext();
        var kayit = db.Basvurular.FirstOrDefault(b => b.Id == _seciliId);
        if (kayit is not null)
            _cmbFirma.SelectedValue = kayit.FirmaId;
    }

    private void BtnEkle_Click(object? sender, EventArgs e)
    {
        if (_cmbFirma.SelectedValue is not int firmaId || string.IsNullOrWhiteSpace(_txtPozisyon.Text))
        {
            MessageBox.Show("Firma ve pozisyon gir.", "Uyarı");
            return;
        }

        using var db = new BasvuruDbContext();
        if (_cmbTur.Text == "İş")
        {
            var isKaydi = new IsBasvurusu
            {
                FirmaId = firmaId,
                Pozisyon = _txtPozisyon.Text.Trim()
            };
            db.Basvurular.Add(isKaydi);
        }
        else
        {
            var stajKaydi = new StajBasvurusu
            {
                FirmaId = firmaId,
                Pozisyon = _txtPozisyon.Text.Trim(),
                ZorunluIsGunu = (int)_numGun.Value
            };
            db.Basvurular.Add(stajKaydi);
        }

        db.SaveChanges();
        Listele();
    }

    private void BtnGuncelle_Click(object? sender, EventArgs e)
    {
        if (_seciliId is null || _cmbFirma.SelectedValue is not int firmaId)
            return;

        using var db = new BasvuruDbContext();
        var kayit = db.Basvurular.FirstOrDefault(b => b.Id == _seciliId);
        if (kayit is null)
            return;

        kayit.FirmaId = firmaId;
        kayit.Pozisyon = _txtPozisyon.Text.Trim();
        if (kayit is StajBasvurusu staj)
            staj.ZorunluIsGunu = (int)_numGun.Value;

        db.SaveChanges();
        Listele();
    }

    private void BtnSil_Click(object? sender, EventArgs e)
    {
        if (_seciliId is null)
            return;

        using var db = new BasvuruDbContext();
        var kayit = db.Basvurular.FirstOrDefault(b => b.Id == _seciliId);
        if (kayit is null)
            return;

        db.Basvurular.Remove(kayit);
        db.SaveChanges();
        _seciliId = null;
        Listele();
    }

    private async void BtnAnalizEt_Click(object? sender, EventArgs e)
    {
        if (_seciliId is null)
        {
            MessageBox.Show("Lütfen listeden bir başvuru seç.", "Uyarı");
            return;
        }

        _btnAnalizEt.Enabled = false;
        try
        {
            using var db = new BasvuruDbContext();
            var kayit = db.Basvurular.Include(b => b.Firma).FirstOrDefault(b => b.Id == _seciliId);
            if (kayit is null)
                return;

            var staj = kayit as StajBasvurusu;
            int? zorunluGun = staj?.ZorunluIsGunu;

            _txtAnalizSonuc.Text = await _aiAnalizServisi.BasvuruAnalizEtAsync(
                firmaAdi: kayit.Firma?.Ad ?? "Bilinmeyen Firma",
                sektor: kayit.Firma?.Sektor ?? "Genel",
                sehir: kayit.Firma?.Sehir ?? "Belirtilmemiş",
                pozisyon: kayit.Pozisyon,
                zorunluIsGunu: zorunluGun);
        }
        finally
        {
            _btnAnalizEt.Enabled = true;
        }
    }
}