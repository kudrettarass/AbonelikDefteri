using System.ComponentModel.DataAnnotations;
using AbonelikDefteri.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.RateLimiting;

namespace AbonelikDefteri.Pages;

[EnableRateLimiting("kimlik")]
public class HesapSilModel : PageModel
{
    private readonly UserManager<Kullanici> _kullanicilar;
    private readonly SignInManager<Kullanici> _oturum;
    private readonly ILogger<HesapSilModel> _log;

    public HesapSilModel(
        UserManager<Kullanici> kullanicilar,
        SignInManager<Kullanici> oturum,
        ILogger<HesapSilModel> log)
    {
        _kullanicilar = kullanicilar;
        _oturum = oturum;
        _log = log;
    }

    [BindProperty]
    [Required(ErrorMessage = "Parolanı yaz")]
    [DataType(DataType.Password)]
    public string Parola { get; set; } = "";

    public void OnGet()
    {
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        var kullanici = await _kullanicilar.GetUserAsync(User);
        if (kullanici == null)
        {
            return RedirectToPage("/Giris");
        }

        var sonuc = await _oturum.CheckPasswordSignInAsync(kullanici, Parola, lockoutOnFailure: true);

        if (sonuc.IsLockedOut)
        {
            ModelState.AddModelError(string.Empty, "Çok fazla hatalı deneme yapıldı. Bir süre sonra tekrar deneyin.");
            return Page();
        }

        if (!sonuc.Succeeded)
        {
            ModelState.AddModelError(nameof(Parola), "Parola hatalı.");
            return Page();
        }

        var silme = await _kullanicilar.DeleteAsync(kullanici);

        if (!silme.Succeeded)
        {
            _log.LogError("Hesap silinemedi: {Kodlar}", string.Join(", ", silme.Errors.Select(e => e.Code)));
            ModelState.AddModelError(string.Empty, "Hesap silinemedi. Lütfen tekrar dene.");
            return Page();
        }

        await _oturum.SignOutAsync();

        TempData["Mesaj"] = "Hesabın ve bütün verilerin silindi.";
        return RedirectToPage("/Index");
    }
}