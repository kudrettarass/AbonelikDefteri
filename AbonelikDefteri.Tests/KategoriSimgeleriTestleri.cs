using AbonelikDefteri.Models;
using AbonelikDefteri.Services;
using Xunit;

namespace AbonelikDefteri.Tests;

public class KategoriSimgeleriTestleri
{
    [Fact]
    public void Her_Kategorinin_Simgesi_Vardir()
    {
        Assert.All(Enum.GetValues<AbonelikKategorisi>(), k =>
        {
            var svg = KategoriSimgeleri.Svg(k);

            Assert.StartsWith("<svg", svg);
            Assert.EndsWith("</svg>", svg);
        });
    }

    [Fact]
    public void Her_Kategorinin_Sinifi_Farklidir()
    {
        var siniflar = Enum.GetValues<AbonelikKategorisi>().Select(KategoriSimgeleri.Sinif).ToList();

        Assert.Equal(siniflar.Count, siniflar.Distinct().Count());
    }

    [Fact]
    public void Her_Kategorinin_Metni_Farklidir()
    {
        var metinler = Enum.GetValues<AbonelikKategorisi>().Select(k => k.Metin()).ToList();

        Assert.All(metinler, m => Assert.False(string.IsNullOrWhiteSpace(m)));
        Assert.Equal(metinler.Count, metinler.Distinct().Count());
    }

    [Theory]
    [InlineData("Disney+", "disney")]
    [InlineData("Amazon Prime", "amazonprime")]
    [InlineData("İnternet", "internet")]
    [InlineData("Çay & Kahve", "caykahve")]
    [InlineData("iCloud+", "icloud")]
    public void Logo_Dosya_Anahtari_Dogru_Uretilir(string ad, string beklenen)
    {
        Assert.Equal(beklenen, ServisGorselleri.Anahtar(ad));
    }

    [Fact]
    public void Hizli_Secim_Listesi_Makul_Uzunluktadir()
    {
        var sayi = PopulerServisler.Liste.Count(s => s.Hizli);

        Assert.InRange(sayi, 6, 14);
    }
}