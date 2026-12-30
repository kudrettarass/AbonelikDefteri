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

    public async Task<Abonelik> EkleAsync(string kullaniciId, AbonelikGirdisi girdi)
    {
        var abonelik = new Abonelik();
        Uygula(abonelik, girdi);

        return await EkleAsync(kullaniciId, abonelik);
    }

    public async Task<bool> GuncelleAsync(int id, string kullaniciId, AbonelikGirdisi girdi)
    {
        var abonelik = await BulAsync(id, kullaniciId);
        if (abonelik == null)
        {
            return false;
        }

        Uygula(abonelik, girdi);
        await _db.SaveChangesAsync();

        return true;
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

    public async Task YenilemeTarihleriniGuncelleAsync(string kullaniciId)
    {
        var bugun = Zaman.Bugun();

        var eskiler = await _db.Abonelikler
            .Where(a => a.KullaniciId == kullaniciId
                        && a.Durum != AbonelikDurumu.Iptal
                        && a.SonrakiYenileme < bugun)
            .ToListAsync();

        foreach (var abonelik in eskiler)
        {
            abonelik.SonrakiYenileme = YenilemeHesaplayici.SonrakiYenileme(abonelik.BaslangicTarihi, abonelik.Donem, bugun);
        }

        if (eskiler.Count > 0)
        {
            await _db.SaveChangesAsync();
        }
    }

    private static void Uygula(Abonelik hedef, AbonelikGirdisi girdi)
    {
        ParaYardimcisi.TryKurusaCevir(girdi.Fiyat, out var kurus);

        hedef.Ad = girdi.Ad.Trim();
        hedef.Kategori = girdi.Kategori;
        hedef.FiyatKurus = kurus;
        hedef.ParaBirimi = girdi.ParaBirimi;
        hedef.Donem = girdi.Donem;
        hedef.BaslangicTarihi = girdi.BaslangicTarihi!.Value;
        hedef.SonrakiYenileme = YenilemeHesaplayici.SonrakiYenileme(hedef.BaslangicTarihi, hedef.Donem, Zaman.Bugun());
        hedef.DenemeBitisi = girdi.DenemeBitisi;
        hedef.Not = string.IsNullOrWhiteSpace(girdi.Not) ? null : girdi.Not.Trim();
        hedef.Durum = girdi.Durum;
    }
}