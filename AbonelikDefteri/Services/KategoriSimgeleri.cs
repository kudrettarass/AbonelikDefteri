using AbonelikDefteri.Models;

namespace AbonelikDefteri.Services;

public static class KategoriSimgeleri
{
    private const string Baslangic = """<svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true">""";
    private const string Bitis = "</svg>";

    public static string Svg(AbonelikKategorisi kategori)
    {
        var icerik = kategori switch
        {
            AbonelikKategorisi.Eglence => """<rect x="3" y="4" width="18" height="13" rx="2"/><path d="M10 8.5v5l4.5-2.5z"/><path d="M8 21h8M12 17v4"/>""",
            AbonelikKategorisi.Muzik => """<path d="M9 18V6l11-2v12"/><circle cx="6.5" cy="18" r="2.5"/><circle cx="17.5" cy="16" r="2.5"/>""",
            AbonelikKategorisi.Yazilim => """<path d="M6.5 18.5a4 4 0 0 1-.4-7.98A6 6 0 0 1 17.6 9a4.75 4.75 0 0 1-.1 9.5z"/>""",
            AbonelikKategorisi.Haber => """<rect x="4" y="3" width="14" height="18" rx="2"/><path d="M8 8h6M8 12h6M8 16h4"/><path d="M18 8h2a1 1 0 0 1 1 1v9a3 3 0 0 1-3 3"/>""",
            AbonelikKategorisi.Egitim => """<path d="M2 9l10-5 10 5-10 5z"/><path d="M6 11.5V16c0 1.7 2.7 3 6 3s6-1.3 6-3v-4.5"/><path d="M22 9v5"/>""",
            AbonelikKategorisi.Saglik => """<path d="M12 20.5s-8-4.7-8-10.6A4.4 4.4 0 0 1 12 7.3a4.4 4.4 0 0 1 8 2.6c0 5.9-8 10.6-8 10.6z"/>""",
            AbonelikKategorisi.Alisveris => """<path d="M5 8h14l-1 12.5H6z"/><path d="M9 8V6.5a3 3 0 0 1 6 0V8"/>""",
            AbonelikKategorisi.Fatura => """<path d="M2.5 9a14 14 0 0 1 19 0"/><path d="M6 12.5a9 9 0 0 1 12 0"/><path d="M9.2 16a4.5 4.5 0 0 1 5.6 0"/><circle cx="12" cy="19.5" r="1"/>""",
            _ => """<rect x="4" y="4" width="7" height="7" rx="1.5"/><rect x="13" y="4" width="7" height="7" rx="1.5"/><rect x="4" y="13" width="7" height="7" rx="1.5"/><rect x="13" y="13" width="7" height="7" rx="1.5"/>"""
        };

        return Baslangic + icerik + Bitis;
    }

    public static string Sinif(AbonelikKategorisi kategori)
    {
        return "simge-" + kategori.ToString().ToLowerInvariant();
    }
}