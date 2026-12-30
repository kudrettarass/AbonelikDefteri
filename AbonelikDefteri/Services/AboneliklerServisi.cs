using AbonelikDefteri.Data;
using AbonelikDefteri.Models;
using Microsoft.EntityFrameworkCore;

namespace AbonelikDefteri.Services;

public class AboneliklerServisi
{
    private readonly UygulamaDbContext _db;

    public AboneliklerServisi(UygulamaDbContext db)
    {
        _db = db;
    }

    public Task<List<Abonelik>> ListeleAsync(string kullaniciId)
    {
        return _db.Abonelikler
            .AsNoTracking()
            .Where(a => a.KullaniciId == kullaniciId)
            .OrderBy(a => a.SonrakiYenileme)
            .ToListAsync();
    }

    public Task<Abonelik?> BulAsync(int id, string kullaniciId)
    {
        return _db.Abonelikler.FirstOrDefaultAsync(a => a.Id == id && a.KullaniciId == kullaniciId);
    }

    public async Task<Abonelik> EkleAsync(string kullaniciId, Abonelik abonelik)
    {
        // Kullanıcı kimliği her zaman oturumdan gelir, formdan gelen değere güvenilmez
        abonelik.Id = 0;
        abonelik.KullaniciId = kullaniciId;
        abonelik.OlusturmaTarihi = DateTime.UtcNow;

        _db.Abonelikler.Add(abonelik);
        await _db.SaveChangesAsync();

        return abonelik;
    }

    public async Task<bool> SilAsync(int id, string kullaniciId)
    {
        var abonelik = await BulAsync(id, kullaniciId);
        if (abonelik == null)
        {
            return false;
        }

        _db.Abonelikler.Remove(abonelik);
        await _db.SaveChangesAsync();
        return true;
    }
}