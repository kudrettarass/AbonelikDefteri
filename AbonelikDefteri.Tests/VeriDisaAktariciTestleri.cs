using System.Globalization;
using System.Text.Json;
using AbonelikDefteri.Models;
using AbonelikDefteri.Services;
using Xunit;

namespace AbonelikDefteri.Tests;

public class VeriDisaAktariciTestleri
{
    private static DateOnly Tarih(string metin)
    {
        return DateOnly.ParseExact(metin, "yyyy-MM-dd", CultureInfo.InvariantCulture);
    }

    private static Abonelik Kayit(string ad = "Netflix", string? not = null)
    {
        return new Abonelik
        {
            Ad = ad,
            Kategori = AbonelikKategorisi.Eglence,
            FiyatKurus = 22999,
            ParaBirimi = "TRY",
            Donem = YenilemeDonemi.Aylik,
            BaslangicTarihi = Tarih("2027-01-01"),
            SonrakiYenileme = Tarih("2027-01-15"),
            Durum = AbonelikDurumu.Aktif,
            Not = not
        };
    }

    [Fact]
    public void Csv_Satiri_Beklenen_Bicimde_Olur()
    {
        var csv = VeriDisaAktarici.Csv(new[] { Kayit(not: "a;b") });

        var satirlar = csv.Split("\r\n", StringSplitOptions.RemoveEmptyEntries);

        Assert.Equal(2, satirlar.Length);
        Assert.Equal("Netflix;Eğlence;229,99;TRY;Aylık;01.01.2027;15.01.2027;;Aktif;\"a;b\"", satirlar[1]);
    }

    [Theory]
    [InlineData("=1+1", "'=1+1")]
    [InlineData("+5", "'+5")]
    [InlineData("-5", "'-5")]
    [InlineData("@kullanici", "'@kullanici")]
    [InlineData("normal", "normal")]
    [InlineData("", "")]
    public void Formul_Gibi_Baslayan_Hucreler_Etkisizlestirilir(string girdi, string beklenen)
    {
        Assert.Equal(beklenen, VeriDisaAktarici.CsvHucre(girdi));
    }

    [Fact]
    public void Ayirici_Tirnak_Ve_Satir_Sonu_Kacirilir()
    {
        Assert.Equal("\"a;b\"", VeriDisaAktarici.CsvHucre("a;b"));
        Assert.Equal("\"Ali \"\"x\"\"\"", VeriDisaAktarici.CsvHucre("Ali \"x\""));
        Assert.Equal("\"a\nb\"", VeriDisaAktarici.CsvHucre("a\nb"));
    }

    [Fact]
    public void Json_Alanlari_Dogru_Yazilir()
    {
        var json = VeriDisaAktarici.Json(new[] { Kayit("Şarkı Uygulaması") }, new DateTime(2027, 1, 10, 9, 0, 0));

        using var belge = JsonDocument.Parse(json);
        var abonelik = belge.RootElement.GetProperty("abonelikler")[0];

        Assert.Equal("Şarkı Uygulaması", abonelik.GetProperty("ad").GetString());
        Assert.Equal(22999, abonelik.GetProperty("fiyatKurus").GetInt64());
        Assert.Equal("Eglence", abonelik.GetProperty("kategori").GetString());
        Assert.Equal("2027-01-01", abonelik.GetProperty("baslangicTarihi").GetString());
        Assert.Equal("2027-01-10T09:00:00Z", belge.RootElement.GetProperty("disaAktarmaTarihi").GetString());
    }

    [Fact]
    public void Json_Turkce_Karakterleri_Oldugu_Gibi_Yazar()
    {
        var json = VeriDisaAktarici.Json(new[] { Kayit("Şarkı") }, DateTime.UtcNow);

        Assert.Contains("Şarkı", json);
    }
}