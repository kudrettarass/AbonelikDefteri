using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Text.RegularExpressions;

namespace AbonelikDefteri.Services;

public static class ParaYardimcisi
{
    public static readonly string[] Desteklenen = { "TRY", "USD", "EUR", "GBP" };

    private static readonly Regex FiyatDeseni = new(@"^([0-9]{1,9})(?:[.,]([0-9]{1,2}))?$", RegexOptions.Compiled);

    public static bool TryKurusaCevir(string? girdi, out long kurus)
    {
        kurus = 0;

        if (string.IsNullOrWhiteSpace(girdi))
        {
            return false;
        }

        var eslesme = FiyatDeseni.Match(girdi.Trim());
        if (!eslesme.Success)
        {
            return false;
        }

        var lira = long.Parse(eslesme.Groups[1].Value, CultureInfo.InvariantCulture);
        var kurusKismi = eslesme.Groups[2].Success
            ? int.Parse(eslesme.Groups[2].Value.PadRight(2, '0'), CultureInfo.InvariantCulture)
            : 0;

        kurus = lira * 100 + kurusKismi;
        return true;
    }

    public static string DuzenlemeMetni(long kurus)
    {
        return $"{kurus / 100},{kurus % 100:00}";
    }

    public static string Metin(long kurus, string paraBirimi)
    {
        var lira = kurus / 100;
        var kurusKismi = kurus % 100;
        var liraMetni = lira.ToString("N0", CultureInfo.InvariantCulture).Replace(",", ".");

        var sembol = paraBirimi switch
        {
            "TRY" => "₺",
            "USD" => "$",
            "EUR" => "€",
            "GBP" => "£",
            _ => paraBirimi
        };

        return $"{liraMetni},{kurusKismi:00} {sembol}";
    }
}

[AttributeUsage(AttributeTargets.Property)]
public class FiyatBicimiAttribute : ValidationAttribute
{
    public FiyatBicimiAttribute() : base("Fiyatı 229,99 gibi yazın (en fazla iki kuruş hanesi).")
    {
    }

    public override bool IsValid(object? value)
    {
        return value is string metin && ParaYardimcisi.TryKurusaCevir(metin, out _);
    }
}

[AttributeUsage(AttributeTargets.Property)]
public class MakulTarihAttribute : ValidationAttribute
{
    public MakulTarihAttribute() : base("Tarih makul bir aralıkta olmalı.")
    {
    }

    public override bool IsValid(object? value)
    {
        if (value is null)
        {
            return true;
        }

        if (value is not DateOnly tarih)
        {
            return false;
        }

        var bugun = Zaman.Bugun();
        return tarih.Year >= 2000 && tarih.Year <= bugun.Year + 10;
    }
}