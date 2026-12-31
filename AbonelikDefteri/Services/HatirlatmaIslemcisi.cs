using AbonelikDefteri.Data;
using Microsoft.EntityFrameworkCore;

namespace AbonelikDefteri.Services;

public class HatirlatmaIslemcisi
{
    private readonly UygulamaDbContext _db;
    private readonly IEpostaGondericisi _eposta;
    private readonly BaglantiOlusturucu _baglanti;
    private readonly ILogger<HatirlatmaIslemcisi> _log;

    public HatirlatmaIslemcisi(
        UygulamaDbContext db,
        IEpostaGondericisi eposta,
        BaglantiOlusturucu baglanti,
        ILogger<HatirlatmaIslemcisi> log)
    {
        _db = db;
        _eposta = eposta;
        _baglanti = baglanti;
        _log = log;
    }

    public async Task<int> CalistirAsync(DateOnly bugun, CancellationToken iptal = default)
    {
        var kullanicilar = await _db.Users
            .Where(k => !k.HatirlatmaKapali && k.EmailConfirmed && k.Email != null)
            .ToListAsync(iptal);

        var gonderilen = 0;

        foreach (var kullanici in kullanicilar)
        {
            var abonelikler = await _db.Abonelikler
                .Where(a => a.KullaniciId == kullanici.Id)
                .ToListAsync(iptal);

            var liste = HatirlatmaHesaplayici.Gonderilecekler(abonelikler, bugun, kullanici.HatirlatmaGunu);
            if (liste.Count == 0)
            {
                continue;
            }

            try
            {
                var mesaj = EpostaSablonlari.Hatirlatma(kullanici.Email!, liste, _baglanti.Mutlak("/Ayarlar"));
                await _eposta.GonderAsync(mesaj, iptal);
            }
            catch (Exception hata) when (hata is not OperationCanceledException)
            {
                _log.LogError(hata, "Hatırlatma e-postası gönderilemedi.");
                continue;
            }

            foreach (var oge in liste)
            {
                oge.Abonelik.SonHatirlatilanYenileme = oge.Tarih;
            }

            await _db.SaveChangesAsync(iptal);
            gonderilen++;
        }

        return gonderilen;
    }
}