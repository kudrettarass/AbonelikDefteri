using System.Text;
using AbonelikDefteri.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.AspNetCore.WebUtilities;

namespace AbonelikDefteri.Pages;

[EnableRateLimiting("kimlik")]
public class EpostaDogrulaModel : PageModel
{
    private readonly UserManager<Kullanici> _kullanicilar;

    public EpostaDogrulaModel(UserManager<Kullanici> kullanicilar)
    {
        _kullanicilar = kullanicilar;
    }

    public bool Basarili { get; set; }

    public async Task<IActionResult> OnGetAsync(string? kullaniciId, string? kod)
    {
        if (string.IsNullOrEmpty(kullaniciId) || string.IsNullOrEmpty(kod))
        {
            return RedirectToPage("/Index");
        }

        var kullanici = await _kullanicilar.FindByIdAsync(kullaniciId);
        if (kullanici == null)
        {
            return Page();
        }

        try
        {
            var cozulen = Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(kod));
            var sonuc = await _kullanicilar.ConfirmEmailAsync(kullanici, cozulen);
            Basarili = sonuc.Succeeded;
        }
        catch (FormatException)
        {
            Basarili = false;
        }

        return Page();
    }
}