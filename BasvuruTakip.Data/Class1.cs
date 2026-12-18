namespace BasvuruTakip.Data;

public enum BasvuruTuru
{
    Staj = 1,
    Is = 2
}

public enum BasvuruDurumu
{
    Taslak = 0,
    Basvuruldu = 1,
    Mulakat = 2,
    Teklif = 3,
    Red = 4
}

public abstract class BaseEntity
{
    public int Id { get; set; }
    public DateTime OlusturmaTarihi { get; init; } = DateTime.UtcNow;
}

public class Firma : BaseEntity
{
    public string Ad { get; set; } = string.Empty;
    public string Sektor { get; set; } = string.Empty;
    public string Sehir { get; set; } = string.Empty;
    public List<BasvuruKaydi> Basvurular { get; set; } = [];
}

public abstract class BasvuruKaydi : BaseEntity
{
    public int FirmaId { get; set; }
    public Firma? Firma { get; set; }
    public string Pozisyon { get; set; } = string.Empty;
    public BasvuruDurumu Durum { get; private set; } = BasvuruDurumu.Taslak;
    public DateTime BasvuruTarihi { get; set; } = DateTime.Today;
    public abstract BasvuruTuru Tur { get; }

    public void DurumGuncelle(BasvuruDurumu yeniDurum)
    {
        if (Durum == BasvuruDurumu.Red && yeniDurum == BasvuruDurumu.Mulakat)
            throw new InvalidOperationException("Reddedilen başvurudan doğrudan mülakata geçilemez.");

        Durum = yeniDurum;
    }
}

public sealed class StajBasvurusu : BasvuruKaydi
{
    public override BasvuruTuru Tur => BasvuruTuru.Staj;
    public int ZorunluIsGunu { get; set; } = 20;
}

public sealed class IsBasvurusu : BasvuruKaydi
{
    public override BasvuruTuru Tur => BasvuruTuru.Is;
    public decimal? BeklenenMaas { get; set; }
}