using AbonelikDefteri.Models;
using AbonelikDefteri.Services;
using Microsoft.AspNetCore.Identity;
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

    public List<Abonelik> Kayitlar { get; set; } = new();
    public DateOnly Bugun { get; set; }

    public async Task OnGetAsync()
    {
        var kullaniciId = _kullanicilar.GetUserId(User)!;

        await _abonelikler.YenilemeTarihleriniGuncelleAsync(kullaniciId);
        var liste = await _abonelikler.ListeleAsync(kullaniciId);

        Kayitlar = liste
            .OrderBy(a => a.Durum == AbonelikDurumu.Aktif ? 0 : 1)
            .ThenBy(a => a.SonrakiYenileme)
            .ToList();

        Bugun = Zaman.Bugun();
    }
}