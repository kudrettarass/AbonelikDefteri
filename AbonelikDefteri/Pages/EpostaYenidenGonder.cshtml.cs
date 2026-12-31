using System.ComponentModel.DataAnnotations;
using AbonelikDefteri.Models;
using AbonelikDefteri.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.RateLimiting;

namespace AbonelikDefteri.Pages;

[EnableRateLimiting("kimlik")]
public class EpostaYenidenGonderModel : PageModel
{
    private readonly UserManager<Kullanici> _kullanicilar;
    private readonly DogrulamaEpostasiServisi _dogrulama;
    private readonly ILogger<EpostaYenidenGonderModel> _log;

    public EpostaYenidenGonderModel(
        UserManager<Kullanici> kullanicilar,
        DogrulamaEpostasiServisi dogrulama,
        ILogger<EpostaYenidenGonderModel> log)
    {
        _kullanicilar = kullanicilar;
        _dogrulama = dogrulama;
        _log = log;
    }

    [BindProperty]
    [Required(ErrorMessage = "E-posta gerekli")]
    [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi girin")]
    public string Eposta { get; set; } = "";

    public bool Gonderildi { get; set; }

    public void OnGet()
    {
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        var kullanici = await _kullanicilar.FindByEmailAsync(Eposta);

        if (kullanici != null && !kullanici.EmailConfirmed)
        {
            try
            {
                await _dogrulama.GonderAsync(kullanici);
            }
            catch (Exception hata) when (hata is not OperationCanceledException)
            {
                _log.LogError(hata, "Doğrulama e-postası gönderilemedi.");
            }
        }

        // Adres kayıtlı olsa da olmasa da aynı cevap verilir
        Gonderildi = true;
        return Page();
    }
}