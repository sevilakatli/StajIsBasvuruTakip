using BasvuruTakip.Data;

namespace BasvuruTakip.Services;

public interface IBasvuruServisi
{
    void Ekle(StajBasvurusu basvuru);
    List<StajBasvurusu> Listele();
}

public class BasvuruServisi : IBasvuruServisi
{
    public void Ekle(StajBasvurusu basvuru)
    {
        using var db = new BasvuruDbContext();
        db.Database.EnsureCreated();
        db.Basvurular.Add(basvuru);
        db.SaveChanges();
    }

    public List<StajBasvurusu> Listele()
    {
        using var db = new BasvuruDbContext();
        db.Database.EnsureCreated();
        return db.Basvurular
            .OfType<StajBasvurusu>()
            .OrderByDescending(x => x.Id)
            .ToList();
    }
}