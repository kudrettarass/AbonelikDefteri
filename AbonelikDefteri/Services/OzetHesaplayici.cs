using AbonelikDefteri.Models;

namespace AbonelikDefteri.Services;

public record ParaToplami(string ParaBirimi, long AylikKurus, long YillikKurus);

public record ParaTutari(string ParaBirimi, long Kurus);

public record KategoriPayi(AbonelikKategorisi Kategori, long AylikKurus, double Yuzde);

public record YaklasanYenileme(Abonelik Abonelik, DateOnly Tarih, int KalanGun);

public static class OzetHesaplayici
{
    public static List<ParaToplami> Toplamlar(IEnumerable<Abonelik> abonelikler)
    {
        return abonelikler
            .Where(a => a.Durum == AbonelikDurumu.Aktif)
            .GroupBy(a => a.ParaBirimi)
            .Select(g => new ParaToplami(
                g.Key,
                g.Sum(a => YenilemeHesaplayici.AylikMaliyetKurus(a.FiyatKurus, a.Donem)),
                g.Sum(a => YenilemeHesaplayici.YillikMaliyetKurus(a.FiyatKurus, a.Donem))))
            .OrderBy(t => ParaSirasi(t.ParaBirimi))
            .ThenBy(t => t.ParaBirimi)
            .ToList();
    }

    public static List<KategoriPayi> KategoriPaylari(IEnumerable<Abonelik> abonelikler, string paraBirimi)
    {
        var gruplar = abonelikler
            .Where(a => a.Durum == AbonelikDurumu.Aktif && a.ParaBirimi == paraBirimi)
            .GroupBy(a => a.Kategori)
            .Select(g => new
            {
                Kategori = g.Key,
                Tutar = g.Sum(a => YenilemeHesaplayici.AylikMaliyetKurus(a.FiyatKurus, a.Donem))
            })
            .OrderByDescending(g => g.Tutar)
            .ToList();

        var toplam = gruplar.Sum(g => g.Tutar);
        if (toplam == 0)
        {
            return new List<KategoriPayi>();
        }

        return gruplar
            .Select(g => new KategoriPayi(g.Kategori, g.Tutar, g.Tutar * 100.0 / toplam))
            .ToList();
    }

    public static List<YaklasanYenileme> Yaklasanlar(IEnumerable<Abonelik> abonelikler, DateOnly bugun, int gunSayisi)
    {
        var son = bugun.AddDays(gunSayisi);
        var sonuc = new List<YaklasanYenileme>();

        foreach (var abonelik in abonelikler.Where(a => a.Durum == AbonelikDurumu.Aktif))
        {
            var tarih = YenilemeHesaplayici.SonrakiYenileme(abonelik.BaslangicTarihi, abonelik.Donem, bugun);

            while (tarih <= son)
            {
                sonuc.Add(new YaklasanYenileme(abonelik, tarih, tarih.DayNumber - bugun.DayNumber));
                tarih = YenilemeHesaplayici.SonrakiYenileme(abonelik.BaslangicTarihi, abonelik.Donem, tarih.AddDays(1));
            }
        }

        return sonuc
            .OrderBy(y => y.Tarih)
            .ThenBy(y => y.Abonelik.Ad)
            .ToList();
    }

    public static List<ParaTutari> YaklasanToplamlar(IEnumerable<YaklasanYenileme> yenilemeler)
    {
        return yenilemeler
            .GroupBy(y => y.Abonelik.ParaBirimi)
            .Select(g => new ParaTutari(g.Key, g.Sum(y => y.Abonelik.FiyatKurus)))
            .OrderBy(t => ParaSirasi(t.ParaBirimi))
            .ThenBy(t => t.ParaBirimi)
            .ToList();
    }

    private static int ParaSirasi(string paraBirimi)
    {
        var sira = Array.IndexOf(ParaYardimcisi.Desteklenen, paraBirimi);
        return sira < 0 ? int.MaxValue : sira;
    }
}