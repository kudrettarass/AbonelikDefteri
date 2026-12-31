using System.Globalization;
using AbonelikDefteri.Models;
using AbonelikDefteri.Services;
using Xunit;

namespace AbonelikDefteri.Tests;

public class HatirlatmaHesaplayiciTestleri
{
    private static DateOnly Tarih(string metin)
    {
        return DateOnly.ParseExact(metin, "yyyy-MM-dd", CultureInfo.InvariantCulture);
    }

    private static Abonelik Kayit(
        string baslangic,
        AbonelikDurumu durum = AbonelikDurumu.Aktif,
        string? sonHatirlatilan = null,
        string ad = "Netflix")
    {
        return new Abonelik
        {
            Ad = ad,
            Donem = YenilemeDonemi.Aylik,
            BaslangicTarihi = Tarih(baslangic),
            Durum = durum,
            SonHatirlatilanYenileme = sonHatirlatilan == null ? null : Tarih(sonHatirlatilan)
        };
    }

    [Fact]
    public void Yenileme_Pencere_Icindeyse_Listelenir()
    {
        var oge = Assert.Single(HatirlatmaHesaplayici.Gonderilecekler(new[] { Kayit("2027-01-15") }, Tarih("2027-01-12"), 3));

        Assert.Equal(Tarih("2027-01-15"), oge.Tarih);
        Assert.Equal(3, oge.KalanGun);
    }

    [Fact]
    public void Yenileme_Pencere_Disindaysa_Listelenmez()
    {
        var sonuc = HatirlatmaHesaplayici.Gonderilecekler(new[] { Kayit("2027-01-15") }, Tarih("2027-01-10"), 3);

        Assert.Empty(sonuc);
    }

    [Fact]
    public void Bugun_Yenilenen_Listelenir()
    {
        var oge = Assert.Single(HatirlatmaHesaplayici.Gonderilecekler(new[] { Kayit("2027-01-15") }, Tarih("2027-01-15"), 3));

        Assert.Equal(0, oge.KalanGun);
    }

    [Fact]
    public void Ayni_Yenileme_Icin_Tekrar_Listelenmez()
    {
        var kayit = Kayit("2027-01-15", sonHatirlatilan: "2027-01-15");

        Assert.Empty(HatirlatmaHesaplayici.Gonderilecekler(new[] { kayit }, Tarih("2027-01-12"), 3));
    }

    [Fact]
    public void Sonraki_Donemde_Tekrar_Listelenir()
    {
        var kayit = Kayit("2026-12-15", sonHatirlatilan: "2026-12-15");

        var oge = Assert.Single(HatirlatmaHesaplayici.Gonderilecekler(new[] { kayit }, Tarih("2027-01-13"), 3));

        Assert.Equal(Tarih("2027-01-15"), oge.Tarih);
    }

    [Theory]
    [InlineData(AbonelikDurumu.Duraklatildi)]
    [InlineData(AbonelikDurumu.Iptal)]
    public void Aktif_Olmayan_Abonelikler_Listelenmez(AbonelikDurumu durum)
    {
        var kayit = Kayit("2027-01-15", durum);

        Assert.Empty(HatirlatmaHesaplayici.Gonderilecekler(new[] { kayit }, Tarih("2027-01-12"), 3));
    }

    [Fact]
    public void Liste_Tarihe_Gore_Siralanir()
    {
        var liste = new[]
        {
            Kayit("2027-01-14", ad: "Sonra"),
            Kayit("2027-01-12", ad: "Once")
        };

        var sonuc = HatirlatmaHesaplayici.Gonderilecekler(liste, Tarih("2027-01-11"), 3);

        Assert.Equal("Once", sonuc[0].Abonelik.Ad);
        Assert.Equal("Sonra", sonuc[1].Abonelik.Ad);
    }
}