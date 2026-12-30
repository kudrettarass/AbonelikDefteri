using AbonelikDefteri.Models;
using AbonelikDefteri.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AbonelikDefteri.Pages.Abonelikler;

public class SilModel : PageModel
{
    private readonly AboneliklerServisi _abonelikler;
    private readonly UserManager<Kullanici> _kullanicilar;

    public SilModel(AboneliklerServisi abonelikler, UserManager<Kullanici> kullanicilar)
    {
        _abonelikler = abonelikler;
        _kullanicilar = kullanicilar;
    }

    public Abonelik Kayit { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var kullaniciId = _kullanicilar.GetUserId(User)!;
        var abonelik = await _abonelikler.BulAsync(id, kullaniciId);

        if (abonelik == null)
        {
            return NotFound();
        }

        Kayit = abonelik;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        var kullaniciId = _kullanicilar.GetUserId(User)!;
        var silindi = await _abonelikler.SilAsync(id, kullaniciId);

        if (!silindi)
        {
            return NotFound();
        }

        TempData["Mesaj"] = "Abonelik silindi.";
        return RedirectToPage("Liste");
    }
}