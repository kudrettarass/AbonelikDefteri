using System.ComponentModel.DataAnnotations;
using AbonelikDefteri.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.RateLimiting;

namespace AbonelikDefteri.Pages;

[EnableRateLimiting("kimlik")]
public class GirisModel : PageModel
{
    private readonly SignInManager<Kullanici> _oturum;
    private readonly UserManager<Kullanici> _kullanicilar;
    private readonly ILogger<GirisModel> _log;

    public GirisModel(SignInManager<Kullanici> oturum, UserManager<Kullanici> kullanicilar, ILogger<GirisModel> log)
    {
        _oturum = oturum;
        _kullanicilar = kullanicilar;
        _log = log;
    }

    [BindProperty]
    public GirisBilgisi Girdi { get; set; } = new();

    [BindProperty(SupportsGet = true)]
    public string? DonusAdresi { get; set; }

    public bool DogrulamaGerekli { get; set; }

    public class GirisBilgisi
    {
        [Required(ErrorMessage = "E-posta gerekli")]
        [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi girin")]
        public string Eposta { get; set; } = "";

        [Required(ErrorMessage = "Parola gerekli")]
        [DataType(DataType.Password)]
        public string Parola { get; set; } = "";

        public bool BeniHatirla { get; set; }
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

        // Doğrulanmamış hesabın varlığı sadece doğru parolayı bilen kişiye söylenir
        var kayit = await _kullanicilar.FindByEmailAsync(Girdi.Eposta);
        if (kayit != null && !kayit.EmailConfirmed && await _kullanicilar.CheckPasswordAsync(kayit, Girdi.Parola))
        {
            DogrulamaGerekli = true;
            ModelState.AddModelError(string.Empty, "Giriş yapmadan önce e-posta adresini doğrulaman gerekiyor.");
            return Page();
        }

        var sonuc = await _oturum.PasswordSignInAsync(Girdi.Eposta, Girdi.Parola, Girdi.BeniHatirla, lockoutOnFailure: true);

        if (sonuc.Succeeded)
        {
            if (!string.IsNullOrEmpty(DonusAdresi) && Url.IsLocalUrl(DonusAdresi))
            {
                return LocalRedirect(DonusAdresi);
            }

            return RedirectToPage("/Panel");
        }

        if (sonuc.IsLockedOut)
        {
            _log.LogWarning("Bir hesap hatalı denemeler yüzünden kilitlendi.");
            ModelState.AddModelError(string.Empty, "Çok fazla hatalı deneme yapıldı. Bir süre sonra tekrar deneyin.");
            return Page();
        }

        ModelState.AddModelError(string.Empty, "E-posta veya parola hatalı.");
        return Page();
    }
}