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

        _basvuruServisi.Ekle(new StajBasvurusu
        {
            Pozisyon = "Yazılım Geliştirme Stajyeri",
            ZorunluIsGunu = 20
        });
    }
}