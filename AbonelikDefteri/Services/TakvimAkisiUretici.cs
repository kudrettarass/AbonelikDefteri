using System.Globalization;
using AbonelikDefteri.Models;

namespace AbonelikDefteri.Services;

public static class TakvimAkisiUretici
{
    private const int GunSayisi = 365;

    public static string Uret(IEnumerable<Abonelik> abonelikler, DateOnly bugun, DateTime simdiUtc)
    {
        var satirlar = new List<string>
        {
            "BEGIN:VCALENDAR",
            "VERSION:2.0",
            "PRODID:-//AbonelikDefteri//TR",
            "CALSCALE:GREGORIAN",
            "X-WR-CALNAME:Abonelik Defteri"
        };

        var damga = simdiUtc.ToString("yyyyMMdd'T'HHmmss'Z'", CultureInfo.InvariantCulture);

        foreach (var yenileme in OzetHesaplayici.Yaklasanlar(abonelikler, bugun, GunSayisi))
        {
            var abonelik = yenileme.Abonelik;
            var ozet = $"{abonelik.Ad}: {ParaYardimcisi.Metin(abonelik.FiyatKurus, abonelik.ParaBirimi)}";

            satirlar.Add("BEGIN:VEVENT");
            satirlar.Add($"UID:{abonelik.Id}-{Tarih(yenileme.Tarih)}@abonelikdefteri");
            satirlar.Add($"DTSTAMP:{damga}");
            satirlar.Add($"DTSTART;VALUE=DATE:{Tarih(yenileme.Tarih)}");
            satirlar.Add($"DTEND;VALUE=DATE:{Tarih(yenileme.Tarih.AddDays(1))}");
            satirlar.Add($"SUMMARY:{Kacis(ozet)}");
            satirlar.Add("TRANSP:TRANSPARENT");
            satirlar.Add("END:VEVENT");
        }

        satirlar.Add("END:VCALENDAR");

        return string.Join("\r\n", satirlar) + "\r\n";
    }

    private static string Tarih(DateOnly tarih)
    {
        return tarih.ToString("yyyyMMdd", CultureInfo.InvariantCulture);
    }

    private static string Kacis(string metin)
    {
        return metin
            .Replace("\\", "\\\\")
            .Replace(";", "\\;")
            .Replace(",", "\\,")
            .Replace("\r\n", "\\n")
            .Replace("\n", "\\n")
            .Replace("\r", "");
    }
}