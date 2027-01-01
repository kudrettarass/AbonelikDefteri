using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.WebUtilities;

namespace AbonelikDefteri.Services;

public static class TakvimAnahtari
{
    private static readonly Regex Bicim = new("^[A-Za-z0-9_-]{43}$", RegexOptions.Compiled);

    public static string Uret()
    {
        return WebEncoders.Base64UrlEncode(RandomNumberGenerator.GetBytes(32));
    }

    public static bool GecerliBicim(string? anahtar)
    {
        return anahtar != null && Bicim.IsMatch(anahtar);
    }

    public static string Ozet(string anahtar)
    {
        return Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(anahtar)));
    }
}