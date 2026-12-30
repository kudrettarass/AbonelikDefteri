using AbonelikDefteri.Models;
using AbonelikDefteri.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AbonelikDefteri.Pages.Abonelikler;

public class DuzenleModel : PageModel
{
    private readonly AboneliklerServisi _abonelikler;
    private readonly UserManager<Kullanici> _kullanicilar;

    public DuzenleModel(AboneliklerServisi abonelikler, UserManager<Kullanici> kullanicilar)
    {
        _abonelikler = abonelikler;
        _kullanicilar = kullanicilar;
    }

    [BindProperty]
    public AbonelikGirdisi Girdi { get; set; } = new();

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var kullaniciId = _kullanicilar.GetUserId(User)!;
        var abonelik = await _abonelikler.BulAsync(id, kullaniciId);

        if (abonelik == null)
        {
            return NotFound();
        }

        Girdi = new AbonelikGirdisi
        {
            Ad = abonelik.Ad,
            Kategori = abonelik.Kategori,
            Fiyat = ParaYardimcisi.DuzenlemeMetni(abonelik.FiyatKurus),
            ParaBirimi = abonelik.ParaBirimi,
            Donem = abonelik.Donem,
            BaslangicTarihi = abonelik.BaslangicTarihi,
            DenemeBitisi = abonelik.DenemeBitisi,
            Not = abonelik.Not,
            Durum = abonelik.Durum
        };

        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        var kullaniciId = _kullanicilar.GetUserId(User)!;
        var guncellendi = await _abonelikler.GuncelleAsync(id, kullaniciId, Girdi);

        if (!guncellendi)
        {
            return NotFound();
        }

        TempData["Mesaj"] = "Abonelik güncellendi.";
        return RedirectToPage("Liste");
    }
}