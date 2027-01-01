using System.Globalization;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Unicode;
using AbonelikDefteri.Models;

namespace AbonelikDefteri.Services;

public static class VeriDisaAktarici
{
    private static readonly JsonSerializerOptions JsonSecenekleri = new()
    {
        WriteIndented = true,
        Encoder = JavaScriptEncoder.Create(UnicodeRanges.All),
        Converters = { new JsonStringEnumConverter() }
    };

    public static string Json(IEnumerable<Abonelik> abonelikler, DateTime simdiUtc)
    {
        var veri = new
        {
            disaAktarmaTarihi = simdiUtc.ToString("yyyy-MM-dd'T'HH:mm:ss'Z'", CultureInfo.InvariantCulture),
            abonelikler = abonelikler
                .OrderBy(a => a.Ad)
                .Select(a => new
                {
                    ad = a.Ad,
                    kategori = a.Kategori,
                    fiyatKurus = a.FiyatKurus,
                    paraBirimi = a.ParaBirimi,
                    donem = a.Donem,
                    baslangicTarihi = IsoTarih(a.BaslangicTarihi),
                    sonrakiYenileme = IsoTarih(a.SonrakiYenileme),
                    denemeBitisi = a.DenemeBitisi.HasValue ? IsoTarih(a.DenemeBitisi.Value) : null,
                    durum = a.Durum,
                    notlar = a.Not
                })
                .ToList()
        };

        return JsonSerializer.Serialize(veri, JsonSecenekleri);
    }

    public static string Csv(IEnumerable<Abonelik> abonelikler)
    {
        var sb = new StringBuilder();
        sb.Append("Ad;Kategori;Fiyat;Para birimi;Dönem;Başlangıç tarihi;Sonraki yenileme;Deneme bitişi;Durum;Not\r\n");

        foreach (var a in abonelikler.OrderBy(x => x.Ad))
        {
            var alanlar = new[]
            {
                CsvHucre(a.Ad),
                CsvHucre(a.Kategori.Metin()),
                ParaYardimcisi.DuzenlemeMetni(a.FiyatKurus),
                a.ParaBirimi,
                a.Donem.Metin(),
                TrTarih(a.BaslangicTarihi),
                TrTarih(a.SonrakiYenileme),
                a.DenemeBitisi.HasValue ? TrTarih(a.DenemeBitisi.Value) : "",
                a.Durum.Metin(),
                CsvHucre(a.Not)
            };

            sb.Append(string.Join(";", alanlar)).Append("\r\n");
        }

        return sb.ToString();
    }

    public static string CsvHucre(string? deger)
    {
        if (string.IsNullOrEmpty(deger))
        {
            return "";
        }

        var metin = deger;

        // Excel hücreyi formül sanmasın diye
        if ("=+-@\t\r".Contains(metin[0]))
        {
            metin = "'" + metin;
        }

        if (metin.IndexOfAny(new[] { ';', '"', '\r', '\n' }) >= 0)
        {
            metin = "\"" + metin.Replace("\"", "\"\"") + "\"";
        }

        return metin;
    }

    private static string IsoTarih(DateOnly tarih)
    {
        return tarih.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
    }

    private static string TrTarih(DateOnly tarih)
    {
        return tarih.ToString("dd.MM.yyyy", CultureInfo.InvariantCulture);
    }
}