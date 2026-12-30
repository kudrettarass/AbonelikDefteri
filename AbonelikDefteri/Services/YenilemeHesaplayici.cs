using AbonelikDefteri.Models;

namespace AbonelikDefteri.Services;

public static class YenilemeHesaplayici
{
    public static DateOnly SonrakiYenileme(DateOnly baslangic, YenilemeDonemi donem, DateOnly bugun)
    {
        if (baslangic >= bugun)
        {
            return baslangic;
        }

        if (donem == YenilemeDonemi.Haftalik)
        {
            var gecenGun = bugun.DayNumber - baslangic.DayNumber;
            var hafta = (gecenGun + 6) / 7;
            return baslangic.AddDays(hafta * 7);
        }

        var adimAy = AyAdimi(donem);
        var gecenAy = (bugun.Year - baslangic.Year) * 12 + (bugun.Month - baslangic.Month);
        var adim = gecenAy / adimAy;
        var aday = baslangic.AddMonths(adim * adimAy);

        while (aday < bugun)
        {
            adim++;
            aday = baslangic.AddMonths(adim * adimAy);
        }

        return aday;
    }

    public static long AylikMaliyetKurus(long fiyatKurus, YenilemeDonemi donem)
    {
        var fiyat = (decimal)fiyatKurus;

        var aylik = donem switch
        {
            YenilemeDonemi.Haftalik => fiyat * 52m / 12m,
            YenilemeDonemi.Aylik => fiyat,
            YenilemeDonemi.UcAylik => fiyat / 3m,
            YenilemeDonemi.Yillik => fiyat / 12m,
            _ => throw new ArgumentOutOfRangeException(nameof(donem))
        };

        return (long)Math.Round(aylik, MidpointRounding.AwayFromZero);
    }
    public static long YillikMaliyetKurus(long fiyatKurus, YenilemeDonemi donem)
    {
        return donem switch
        {
            YenilemeDonemi.Haftalik => fiyatKurus * 52,
            YenilemeDonemi.Aylik => fiyatKurus * 12,
            YenilemeDonemi.UcAylik => fiyatKurus * 4,
            YenilemeDonemi.Yillik => fiyatKurus,
            _ => throw new ArgumentOutOfRangeException(nameof(donem))
        };
    }

    private static int AyAdimi(YenilemeDonemi donem)
    {
        return donem switch
        {
            YenilemeDonemi.Aylik => 1,
            YenilemeDonemi.UcAylik => 3,
            YenilemeDonemi.Yillik => 12,
            _ => throw new ArgumentOutOfRangeException(nameof(donem))
        };
    }
}