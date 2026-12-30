using System.ComponentModel.DataAnnotations;
using AbonelikDefteri.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.RateLimiting;

namespace AbonelikDefteri.Pages;

[EnableRateLimiting("kimlik")]
public class KayitModel : PageModel
{
    private readonly UserManager<Kullanici> _kullanicilar;
    private readonly SignInManager<Kullanici> _oturum;

    public KayitModel(UserManager<Kullanici> kullanicilar, SignInManager<Kullanici> oturum)
    {
        _kullanicilar = kullanicilar;
        _oturum = oturum;
    }

    [BindProperty]
    public KayitBilgisi Girdi { get; set; } = new();

    public class KayitBilgisi
    {
        [Required(ErrorMessage = "E-posta gerekli")]
        [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi girin")]
        [StringLength(254)]
        public string Eposta { get; set; } = "";

        [Required(ErrorMessage = "Parola gerekli")]
        [DataType(DataType.Password)]
        [StringLength(128, MinimumLength = 12, ErrorMessage = "Parola en az 12 karakter olmalı")]
        public string Parola { get; set; } = "";

        [Required(ErrorMessage = "Parolayı tekrar girin")]
        [DataType(DataType.Password)]
        [Compare(nameof(Parola), ErrorMessage = "Parolalar aynı değil")]
        public string ParolaTekrar { get; set; } = "";
    }

    public IActionResult OnGet()
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            return RedirectToPage("/Panel");
        }

        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        var kullanici = new Kullanici { UserName = Girdi.Eposta, Email = Girdi.Eposta };
        var sonuc = await _kullanicilar.CreateAsync(kullanici, Girdi.Parola);

        if (!sonuc.Succeeded)
        {
            foreach (var mesaj in sonuc.Errors.Select(e => e.Description).Distinct())
            {
                ModelState.AddModelError(string.Empty, mesaj);
            }

            return Page();
        }

        await _oturum.SignInAsync(kullanici, isPersistent: false);
        return RedirectToPage("/Panel");
    }
}