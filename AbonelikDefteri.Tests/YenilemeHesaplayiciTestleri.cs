using System.Globalization;
using AbonelikDefteri.Models;
using AbonelikDefteri.Services;
using Xunit;

namespace AbonelikDefteri.Tests;

public class YenilemeHesaplayiciTestleri
{
    private static DateOnly Tarih(string metin)
    {
        return DateOnly.ParseExact(metin, "yyyy-MM-dd", CultureInfo.InvariantCulture);
    }

    [Theory]
    [InlineData("2027-03-10", "2027-01-01", YenilemeDonemi.Aylik, "2027-03-10")]
    [InlineData("2027-01-15", "2027-01-15", YenilemeDonemi.Aylik, "2027-01-15")]
    [InlineData("2026-12-15", "2027-01-20", YenilemeDonemi.Aylik, "2027-02-15")]
    [InlineData("2026-12-15", "2027-12-16", YenilemeDonemi.Aylik, "2028-01-15")]
    [InlineData("2027-01-31", "2027-02-01", YenilemeDonemi.Aylik, "2027-02-28")]
    [InlineData("2027-01-31", "2027-03-01", YenilemeDonemi.Aylik, "2027-03-31")]
    [InlineData("2028-01-31", "2028-02-01", YenilemeDonemi.Aylik, "2028-02-29")]
    [InlineData("2027-01-31", "2027-02-01", YenilemeDonemi.UcAylik, "2027-04-30")]
    [InlineData("2028-02-29", "2028-03-01", YenilemeDonemi.Yillik, "2029-02-28")]
    [InlineData("2028-02-29", "2031-03-01", YenilemeDonemi.Yillik, "2032-02-29")]
    [InlineData("2027-01-04", "2027-01-12", YenilemeDonemi.Haftalik, "2027-01-18")]
    [InlineData("2027-01-04", "2027-01-11", YenilemeDonemi.Haftalik, "2027-01-11")]
    public void Sonraki_Yenileme_Dogru_Hesaplanir(string baslangic, string bugun, YenilemeDonemi donem, string beklenen)
    {
        var sonuc = YenilemeHesaplayici.SonrakiYenileme(Tarih(baslangic), donem, Tarih(bugun));

        Assert.Equal(Tarih(beklenen), sonuc);
    }

    [Theory]
    [InlineData(22999, YenilemeDonemi.Aylik, 22999)]
    [InlineData(120000, YenilemeDonemi.Yillik, 10000)]
    [InlineData(30000, YenilemeDonemi.UcAylik, 10000)]
    [InlineData(10000, YenilemeDonemi.UcAylik, 3333)]
    [InlineData(1000, YenilemeDonemi.Haftalik, 4333)]
    public void Aylik_Maliyet_Dogru_Hesaplanir(long fiyatKurus, YenilemeDonemi donem, long beklenen)
    {
        Assert.Equal(beklenen, YenilemeHesaplayici.AylikMaliyetKurus(fiyatKurus, donem));
    }

    [Theory]
    [InlineData(1000, YenilemeDonemi.Haftalik, 52000)]
    [InlineData(1000, YenilemeDonemi.Aylik, 12000)]
    [InlineData(1000, YenilemeDonemi.UcAylik, 4000)]
    [InlineData(1000, YenilemeDonemi.Yillik, 1000)]
    public void Yillik_Maliyet_Dogru_Hesaplanir(long fiyatKurus, YenilemeDonemi donem, long beklenen)
    {
        Assert.Equal(beklenen, YenilemeHesaplayici.YillikMaliyetKurus(fiyatKurus, donem));
    }
}