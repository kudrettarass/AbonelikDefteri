using System.Text;
using AbonelikDefteri.Models;

namespace AbonelikDefteri.Services;

public record ServisSimgesiModeli(string Ad, AbonelikKategorisi Kategori, string Boyut = "");

public class ServisGorselleri
{
    private static readonly string[] Uzantilar = { ".svg", ".png", ".webp", ".jpg" };

    private readonly Dictionary<string, string> _yollar = new();

    public ServisGorselleri(IWebHostEnvironment ortam)
    {
        var klasor = Path.Combine(ortam.WebRootPath ?? "", "img", "servisler");

        if (!Directory.Exists(klasor))
        {
            return;
        }

        foreach (var dosya in Directory.EnumerateFiles(klasor))
        {
            var uzanti = Path.GetExtension(dosya).ToLowerInvariant();

            if (!Uzantilar.Contains(uzanti))
            {
                continue;
            }

            var anahtar = Path.GetFileNameWithoutExtension(dosya).ToLowerInvariant();
            _yollar[anahtar] = "/img/servisler/" + Path.GetFileName(dosya);
        }
    }

    public string? Yol(string servisAdi)
    {
        return _yollar.TryGetValue(Anahtar(servisAdi), out var yol) ? yol : null;
    }

    public static string Anahtar(string ad)
    {
        var sb = new StringBuilder();

        foreach (var karakter in ad.Trim())
        {
            var k = karakter switch
            {
                'ç' or 'Ç' => 'c',
                'ğ' or 'Ğ' => 'g',
                'ı' or 'İ' => 'i',
                'ö' or 'Ö' => 'o',
                'ş' or 'Ş' => 's',
                'ü' or 'Ü' => 'u',
                _ => char.ToLowerInvariant(karakter)
            };

            if (k is >= 'a' and <= 'z' or >= '0' and <= '9')
            {
                sb.Append(k);
            }
        }

        return sb.ToString();
    }
}