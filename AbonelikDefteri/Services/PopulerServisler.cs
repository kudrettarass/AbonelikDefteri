using AbonelikDefteri.Models;

namespace AbonelikDefteri.Services;

public record PopulerServis(string Ad, AbonelikKategorisi Kategori, bool Hizli = false);

public static class PopulerServisler
{
    public static readonly IReadOnlyList<PopulerServis> Liste = new List<PopulerServis>
    {
        new("Netflix", AbonelikKategorisi.Eglence, true),
        new("Disney+", AbonelikKategorisi.Eglence, true),
        new("Amazon Prime", AbonelikKategorisi.Eglence, true),
        new("YouTube Premium", AbonelikKategorisi.Eglence, true),
        new("Max", AbonelikKategorisi.Eglence),
        new("Exxen", AbonelikKategorisi.Eglence),
        new("Gain", AbonelikKategorisi.Eglence),
        new("TOD", AbonelikKategorisi.Eglence),
        new("Spotify", AbonelikKategorisi.Muzik, true),
        new("Apple Music", AbonelikKategorisi.Muzik, true),
        new("Fizy", AbonelikKategorisi.Muzik),
        new("Deezer", AbonelikKategorisi.Muzik),
        new("iCloud+", AbonelikKategorisi.Yazilim, true),
        new("Google One", AbonelikKategorisi.Yazilim, true),
        new("Microsoft 365", AbonelikKategorisi.Yazilim, true),
        new("ChatGPT Plus", AbonelikKategorisi.Yazilim, true),
        new("GitHub Copilot", AbonelikKategorisi.Yazilim),
        new("Duolingo", AbonelikKategorisi.Egitim),
        new("Spor salonu", AbonelikKategorisi.Saglik, true),
        new("İnternet", AbonelikKategorisi.Fatura, true),
        new("Telefon hattı", AbonelikKategorisi.Fatura)
    };
}