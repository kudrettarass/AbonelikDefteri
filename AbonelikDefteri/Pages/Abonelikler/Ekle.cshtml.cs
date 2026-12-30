using AbonelikDefteri.Models;
using AbonelikDefteri.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AbonelikDefteri.Pages.Abonelikler;

public class EkleModel : PageModel
{
    private readonly AboneliklerServisi _abonelikler;
    private readonly UserManager<Kullanici> _kullanicilar;

    public EkleModel(AboneliklerServisi abonelikler, UserManager<Kullanici> kullanicilar)
    {
        _abonelikler = abonelikler;
        _kullanicilar = kullanicilar;
    }

    [BindProperty]
    public AbonelikGirdisi Girdi { get; set; } = new();

    public void OnGet()
    {
        Girdi.BaslangicTarihi = Zaman.Bugun();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        var kullaniciId = _kullanicilar.GetUserId(User)!;
        var kayit = await _abonelikler.EkleAsync(kullaniciId, Girdi);

        TempData["Mesaj"] = $"Abonelik eklendi. Sonraki yenileme: {kayit.SonrakiYenileme:dd.MM.yyyy}.";
        return RedirectToPage("Liste");
    }
}