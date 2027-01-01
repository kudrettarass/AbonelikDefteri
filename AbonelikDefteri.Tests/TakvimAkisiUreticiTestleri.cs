using System.Globalization;
using AbonelikDefteri.Models;
using AbonelikDefteri.Services;
using Xunit;

namespace AbonelikDefteri.Tests;

public class TakvimAkisiUreticiTestleri
{
    private static readonly DateOnly Bugun = new(2027, 1, 10);
    private static readonly DateTime Simdi = new(2027, 1, 10, 9, 0, 0);

    private static DateOnly Tarih(string metin)
    {
        return DateOnly.ParseExact(metin, "yyyy-MM-dd", CultureInfo.InvariantCulture);
    }

    private static Abonelik Kayit(
        string ad = "Netflix",
        AbonelikDurumu durum = AbonelikDurumu.Aktif,
        string baslangic = "2027-01-15",
        int id = 7)
    {
        return new Abonelik
        {
            Id = id,
            Ad = ad,
            FiyatKurus = 22999,
            ParaBirimi = "TRY",
            Donem = YenilemeDonemi.Aylik,
            BaslangicTarihi = Tarih(baslangic),
            Durum = durum
        };
    }

    private static string[] Satirlar(string icerik)
    {
        return icerik.Split("\r\n", StringSplitOptions.RemoveEmptyEntries);
    }

    [Fact]
    public void Aylik_Abonelik_On_Iki_Olay_Uretir()
    {
        var icerik = TakvimAkisiUretici.Uret(new[] { Kayit() }, Bugun, Simdi);

        Assert.Equal(12, Satirlar(icerik).Count(s => s == "BEGIN:VEVENT"));
    }

    [Fact]
    public void Olaylar_Tam_Gun_Olarak_Yazilir()
    {
        var icerik = TakvimAkisiUretici.Uret(new[] { Kayit() }, Bugun, Simdi);

        Assert.Contains("DTSTART;VALUE=DATE:20270115", icerik);
        Assert.Contains("DTEND;VALUE=DATE:20270116", icerik);
    }

    [Fact]
    public void Dosya_Takvim_Basligiyla_Baslar_Ve_Biter()
    {
        var satirlar = Satirlar(TakvimAkisiUretici.Uret(new[] { Kayit() }, Bugun, Simdi));

        Assert.Equal("BEGIN:VCALENDAR", satirlar[0]);
        Assert.Equal("END:VCALENDAR", satirlar[^1]);
    }

    [Fact]
    public void Satir_Sonlari_CRLF_Olur()
    {
        var icerik = TakvimAkisiUretici.Uret(new[] { Kayit() }, Bugun, Simdi);

        Assert.DoesNotContain("\n", icerik.Replace("\r\n", ""));
    }

    [Fact]
    public void Aktif_Olmayan_Abonelik_Olay_Uretmez()
    {
        var icerik = TakvimAkisiUretici.Uret(new[] { Kayit(durum: AbonelikDurumu.Iptal) }, Bugun, Simdi);

        Assert.DoesNotContain("BEGIN:VEVENT", icerik);
    }

    [Fact]
    public void Ozel_Karakterler_Kacirilir()
    {
        var icerik = TakvimAkisiUretici.Uret(new[] { Kayit("A,B;C") }, Bugun, Simdi);

        Assert.Contains("A\\,B\\;C", icerik);
    }

    [Fact]
    public void Satir_Sonu_Iceren_Ad_Dosya_Yapisini_Bozamaz()
    {
        var icerik = TakvimAkisiUretici.Uret(new[] { Kayit("Kotu\r\nEND:VCALENDAR") }, Bugun, Simdi);

        Assert.Equal(1, Satirlar(icerik).Count(s => s == "END:VCALENDAR"));
    }

    [Fact]
    public void Olay_Kimlikleri_Benzersizdir()
    {
        var icerik = TakvimAkisiUretici.Uret(new[] { Kayit(id: 1), Kayit("Spotify", id: 2) }, Bugun, Simdi);

        var kimlikler = Satirlar(icerik).Where(s => s.StartsWith("UID:")).ToList();

        Assert.Equal(24, kimlikler.Count);
        Assert.Equal(kimlikler.Count, kimlikler.Distinct().Count());
    }
}