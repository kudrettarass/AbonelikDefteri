using AbonelikDefteri.Services;
using Xunit;

namespace AbonelikDefteri.Tests;

public class TakvimAnahtariTestleri
{
    [Fact]
    public void Uretilen_Anahtar_43_Karakter_Ve_Gecerli_Bicimde_Olur()
    {
        var anahtar = TakvimAnahtari.Uret();

        Assert.Equal(43, anahtar.Length);
        Assert.True(TakvimAnahtari.GecerliBicim(anahtar));
    }

    [Fact]
    public void Iki_Anahtar_Birbirinden_Farklidir()
    {
        Assert.NotEqual(TakvimAnahtari.Uret(), TakvimAnahtari.Uret());
    }

    [Fact]
    public void Ozet_Sabittir_Ve_Anahtardan_Farklidir()
    {
        var anahtar = TakvimAnahtari.Uret();

        var ozet = TakvimAnahtari.Ozet(anahtar);

        Assert.Equal(ozet, TakvimAnahtari.Ozet(anahtar));
        Assert.NotEqual(anahtar, ozet);
        Assert.Equal(64, ozet.Length);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("kisa")]
    [InlineData("abcdefghijklmnopqrstuvwxyzabcdefghijklmnopq+")]
    [InlineData("abcdefghijklmnopqrstuvwxyzabcdefghijklmnopqrs")]
    public void Gecersiz_Bicimler_Reddedilir(string? anahtar)
    {
        Assert.False(TakvimAnahtari.GecerliBicim(anahtar));
    }
}