using System.Globalization;
using AbonelikDefteri.Models;
using AbonelikDefteri.Services;
using Xunit;

namespace AbonelikDefteri.Tests;

public class OzetHesaplayiciTestleri
{
    private static readonly DateOnly Bugun = new(2027, 1, 10);

    private static DateOnly Tarih(string metin)
    {
        return DateOnly.ParseExact(metin, "yyyy-MM-dd", CultureInfo.InvariantCulture);
    }

    private static Abonelik Kayit(
        string ad,
        long fiyatKurus,
        YenilemeDonemi donem = YenilemeDonemi.Aylik,
        string paraBirimi = "TRY",
        AbonelikKategorisi kategori = AbonelikKategorisi.Eglence,
        AbonelikDurumu durum = AbonelikDurumu.Aktif,
        string baslangic = "2027-01-01")
    {
        return new Abonelik
        {
            Ad = ad,
            FiyatKurus = fiyatKurus,
            Donem = donem,
            ParaBirimi = paraBirimi,
            Kategori = kategori,
            Durum = durum,
            BaslangicTarihi = Tarih(baslangic)
        };
    }

    [Fact]
    public void Toplamlar_Aylik_Ve_Yillik_Hesaplanir()
    {
        var liste = new[] { Kayit("Netflix", 22999), Kayit("Spotify", 3000) };

        var toplam = Assert.Single(OzetHesaplayici.Toplamlar(liste));

        Assert.Equal("TRY", toplam.ParaBirimi);
        Assert.Equal(25999L, toplam.AylikKurus);
        Assert.Equal(311988L, toplam.YillikKurus);
    }

    [Fact]
    public void Aktif_Olmayan_Abonelikler_Toplama_Girmez()
    {
        var liste = new[]
        {
            Kayit("Aktif", 10000),
            Kayit("Duraklatilmis", 50000, durum: AbonelikDurumu.Duraklatildi),
            Kayit("Iptal", 70000, durum: AbonelikDurumu.Iptal)
        };

        var toplam = Assert.Single(OzetHesaplayici.Toplamlar(liste));

        Assert.Equal(10000L, toplam.AylikKurus);
    }

    [Fact]
    public void Para_Birimleri_Ayri_Tutulur_Ve_TRY_Ilk_Gelir()
    {
        var liste = new[] { Kayit("A", 1000, paraBirimi: "USD"), Kayit("B", 2000) };

        var sonuc = OzetHesaplayici.Toplamlar(liste);

        Assert.Equal(2, sonuc.Count);
        Assert.Equal("TRY", sonuc[0].ParaBirimi);
        Assert.Equal("USD", sonuc[1].ParaBirimi);
    }

    [Fact]
    public void Yillik_Abonelik_Aylik_Karsiliga_Bolunur()
    {
        var liste = new[] { Kayit("Yillik", 120000, YenilemeDonemi.Yillik) };

        var toplam = Assert.Single(OzetHesaplayici.Toplamlar(liste));

        Assert.Equal(10000L, toplam.AylikKurus);
        Assert.Equal(120000L, toplam.YillikKurus);
    }

    [Fact]
    public void Kategori_Paylari_Yuzdeye_Cevrilir()
    {
        var liste = new[]
        {
            Kayit("A", 30000, kategori: AbonelikKategorisi.Eglence),
            Kayit("B", 10000, kategori: AbonelikKategorisi.Muzik)
        };

        var paylar = OzetHesaplayici.KategoriPaylari(liste, "TRY");

        Assert.Equal(2, paylar.Count);
        Assert.Equal(AbonelikKategorisi.Eglence, paylar[0].Kategori);
        Assert.Equal(75.0, paylar[0].Yuzde, 5);
        Assert.Equal(25.0, paylar[1].Yuzde, 5);
    }

    [Fact]
    public void Kategori_Paylari_Sadece_Secilen_Para_Birimini_Kapsar()
    {
        var liste = new[]
        {
            Kayit("A", 30000),
            Kayit("B", 5000, paraBirimi: "USD", kategori: AbonelikKategorisi.Yazilim)
        };

        var pay = Assert.Single(OzetHesaplayici.KategoriPaylari(liste, "USD"));

        Assert.Equal(AbonelikKategorisi.Yazilim, pay.Kategori);
        Assert.Equal(100.0, pay.Yuzde, 5);
    }

    [Fact]
    public void Otuz_Gun_Icindeki_Yenileme_Listelenir()
    {
        var liste = new[] { Kayit("Netflix", 22999, baslangic: "2027-01-15") };

        var yenileme = Assert.Single(OzetHesaplayici.Yaklasanlar(liste, Bugun, 30));

        Assert.Equal(Tarih("2027-01-15"), yenileme.Tarih);
        Assert.Equal(5, yenileme.KalanGun);
    }

    [Fact]
    public void Haftalik_Abonelik_Otuz_Gunde_Birden_Fazla_Kez_Listelenir()
    {
        var liste = new[] { Kayit("Gazete", 1000, YenilemeDonemi.Haftalik, baslangic: "2027-01-04") };

        var sonuc = OzetHesaplayici.Yaklasanlar(liste, Bugun, 30);

        Assert.Equal(5, sonuc.Count);
        Assert.Equal(Tarih("2027-01-11"), sonuc[0].Tarih);
        Assert.Equal(Tarih("2027-02-08"), sonuc[4].Tarih);
    }

    [Fact]
    public void Otuz_Gunden_Sonraki_Ve_Aktif_Olmayan_Yenilemeler_Listelenmez()
    {
        var liste = new[]
        {
            Kayit("Yillik", 120000, YenilemeDonemi.Yillik, baslangic: "2027-03-01"),
            Kayit("Iptal", 1000, durum: AbonelikDurumu.Iptal, baslangic: "2027-01-12")
        };

        Assert.Empty(OzetHesaplayici.Yaklasanlar(liste, Bugun, 30));
    }

    [Fact]
    public void Yaklasan_Toplamlar_Para_Birimine_Gore_Toplanir()
    {
        var liste = new[]
        {
            Kayit("Gazete", 1000, YenilemeDonemi.Haftalik, baslangic: "2027-01-04"),
            Kayit("Uygulama", 500, paraBirimi: "USD", baslangic: "2027-01-20")
        };

        var toplamlar = OzetHesaplayici.YaklasanToplamlar(OzetHesaplayici.Yaklasanlar(liste, Bugun, 30));

        Assert.Equal(5000L, toplamlar.Single(t => t.ParaBirimi == "TRY").Kurus);
        Assert.Equal(500L, toplamlar.Single(t => t.ParaBirimi == "USD").Kurus);
    }
}