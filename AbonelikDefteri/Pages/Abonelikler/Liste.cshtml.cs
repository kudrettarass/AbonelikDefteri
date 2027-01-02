using AbonelikDefteri.Models;
using AbonelikDefteri.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AbonelikDefteri.Pages.Abonelikler;

public class ListeModel : PageModel
{
    private readonly AboneliklerServisi _abonelikler;
    private readonly UserManager<Kullanici> _kullanicilar;

    public ListeModel(AboneliklerServisi abonelikler, UserManager<Kullanici> kullanicilar)
    {
        _abonelikler = abonelikler;
        _kullanicilar = kullanicilar;
    }

    [BindProperty(SupportsGet = true)]
    public string? Ara { get; set; }

    [BindProperty(SupportsGet = true)]
    public string? Kategori { get; set; }

    [BindProperty(SupportsGet = true)]
    public string? Sirala { get; set; }

    public List<Abonelik> Kayitlar { get; set; } = new();
    public List<AbonelikKategorisi> KullanilanKategoriler { get; set; } = new();
    public AbonelikKategorisi? SecilenKategori { get; set; }
    public int ToplamKayit { get; set; }
    public DateOnly Bugun { get; set; }

    public async Task OnGetAsync()
    {
        var kullaniciId = _kullanicilar.GetUserId(User)!;

        await _abonelikler.YenilemeTarihleriniGuncelleAsync(kullaniciId);
        var liste = await _abonelikler.ListeleAsync(kullaniciId);

        Bugun = Zaman.Bugun();
        ToplamKayit = liste.Count;
        KullanilanKategoriler = liste.Select(a => a.Kategori).Distinct().OrderBy(k => k.Metin()).ToList();

        IEnumerable<Abonelik> sorgu = liste;

        if (Enum.TryParse<AbonelikKategorisi>(Kategori, out var kategori) && Enum.IsDefined(kategori))
        {
            SecilenKategori = kategori;
            sorgu = sorgu.Where(a => a.Kategori == kategori);
        }

        if (!string.IsNullOrWhiteSpace(Ara))
        {
            var aranan = Ara.Trim();
            sorgu = sorgu.Where(a => a.Ad.Contains(aranan, StringComparison.OrdinalIgnoreCase));
        }

        sorgu = Sirala == "ad"
            ? sorgu.OrderBy(a => a.Ad, StringComparer.CurrentCultureIgnoreCase)
            : sorgu.OrderBy(a => a.Durum == AbonelikDurumu.Aktif ? 0 : 1).ThenBy(a => a.SonrakiYenileme);

        Kayitlar = sorgu.ToList();
    }
}