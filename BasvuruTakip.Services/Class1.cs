using BasvuruTakip.Data;

namespace BasvuruTakip.Services;

public interface IBasvuruServisi
{
    void Ekle(BasvuruKaydi basvuru);
    IReadOnlyList<BasvuruKaydi> Listele();
    void DurumGuncelle(int basvuruId, BasvuruDurumu yeniDurum);
    Dictionary<BasvuruDurumu, int> DurumDagilimi();
}

public sealed class BasvuruServisi : IBasvuruServisi
{
    private readonly List<BasvuruKaydi> _kayitlar = [];
    private int _sonId = 1;

    public void Ekle(BasvuruKaydi basvuru)
    {
        ArgumentNullException.ThrowIfNull(basvuru);
        if (string.IsNullOrWhiteSpace(basvuru.Pozisyon))
            throw new ArgumentException("Pozisyon alanı boş bırakılamaz.", nameof(basvuru));

        basvuru.Id = _sonId++;
        _kayitlar.Add(basvuru);
    }

    public IReadOnlyList<BasvuruKaydi> Listele() => _kayitlar.AsReadOnly();

    public void DurumGuncelle(int basvuruId, BasvuruDurumu yeniDurum)
    {
        var kayit = _kayitlar.FirstOrDefault(x => x.Id == basvuruId)
            ?? throw new KeyNotFoundException("Başvuru kaydı bulunamadı.");

        kayit.DurumGuncelle(yeniDurum);
    }

    public Dictionary<BasvuruDurumu, int> DurumDagilimi()
    {
        var sonuc = Enum.GetValues<BasvuruDurumu>()
            .ToDictionary(d => d, _ => 0);

        foreach (var kayit in _kayitlar)
            sonuc[kayit.Durum]++;

        return sonuc;
    }
}