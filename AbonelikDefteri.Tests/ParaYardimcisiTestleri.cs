using AbonelikDefteri.Services;
using Xunit;

namespace AbonelikDefteri.Tests;

public class ParaYardimcisiTestleri
{
    [Theory]
    [InlineData("229,99", 22999)]
    [InlineData("229.99", 22999)]
    [InlineData("5,5", 550)]
    [InlineData("100", 10000)]
    [InlineData("0", 0)]
    [InlineData("0,05", 5)]
    [InlineData(" 12 ", 1200)]
    public void Gecerli_Fiyat_Kurusa_Cevrilir(string girdi, long beklenen)
    {
        var basarili = ParaYardimcisi.TryKurusaCevir(girdi, out var kurus);

        Assert.True(basarili);
        Assert.Equal(beklenen, kurus);
    }

    [Theory]
    [InlineData("")]
    [InlineData("abc")]
    [InlineData("1,234")]
    [InlineData("-5")]
    [InlineData("12,345")]
    [InlineData("1.299,90")]
    [InlineData("12,")]
    [InlineData(",5")]
    public void Gecersiz_Fiyat_Reddedilir(string girdi)
    {
        Assert.False(ParaYardimcisi.TryKurusaCevir(girdi, out _));
    }

    [Theory]
    [InlineData(22999, "TRY", "229,99 ₺")]
    [InlineData(129900, "TRY", "1.299,00 ₺")]
    [InlineData(5, "TRY", "0,05 ₺")]
    [InlineData(100000000, "TRY", "1.000.000,00 ₺")]
    [InlineData(1500, "USD", "15,00 $")]
    public void Fiyat_Okunur_Bicimde_Yazilir(long kurus, string paraBirimi, string beklenen)
    {
        Assert.Equal(beklenen, ParaYardimcisi.Metin(kurus, paraBirimi));
    }
}