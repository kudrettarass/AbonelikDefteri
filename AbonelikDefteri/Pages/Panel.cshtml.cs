using AbonelikDefteri.Models;
using AbonelikDefteri.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AbonelikDefteri.Pages;

public class PanelModel : PageModel
{
    private readonly AboneliklerServisi _abonelikler;
    private readonly UserManager<Kullanici> _kullanicilar;

    public PanelModel(AboneliklerServisi abonelikler, UserManager<Kullanici> kullanicilar)
    {
        _abonelikler = abonelikler;
        _kullanicilar = kullanicilar;
    }

    public List<Abonelik> Liste { get; set; } = new();
    public string Eposta { get; set; } = "";

    public async Task OnGetAsync()
    {
        var kullaniciId = _kullanicilar.GetUserId(User)!;
        Liste = await _abonelikler.ListeleAsync(kullaniciId);
        Eposta = User.Identity?.Name ?? "";
    }
}