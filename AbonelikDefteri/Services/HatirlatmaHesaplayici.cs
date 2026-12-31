using AbonelikDefteri.Models;

namespace AbonelikDefteri.Services;

public record HatirlatmaOgesi(Abonelik Abonelik, DateOnly Tarih, int KalanGun);

public static class HatirlatmaHesaplayici
{
    public static List<HatirlatmaOgesi> Gonderilecekler(IEnumerable<Abonelik> abonelikler, DateOnly bugun, int gunOnce)
    {
        var sonuc = new List<HatirlatmaOgesi>();

        foreach (var abonelik in abonelikler.Where(a => a.Durum == AbonelikDurumu.Aktif))
        {
            var tarih = YenilemeHesaplayici.SonrakiYenileme(abonelik.BaslangicTarihi, abonelik.Donem, bugun);
            var kalan = tarih.DayNumber - bugun.DayNumber;

            if (kalan > gunOnce)
            {
                continue;
            }

            if (abonelik.SonHatirlatilanYenileme == tarih)
            {
                continue;
            }

            sonuc.Add(new HatirlatmaOgesi(abonelik, tarih, kalan));
        }

        return sonuc
            .OrderBy(o => o.Tarih)
            .ThenBy(o => o.Abonelik.Ad)
            .ToList();
    }
}