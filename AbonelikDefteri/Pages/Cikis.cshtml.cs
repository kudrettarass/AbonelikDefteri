using AbonelikDefteri.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AbonelikDefteri.Pages;

public class CikisModel : PageModel
{
    private readonly SignInManager<Kullanici> _oturum;

    public CikisModel(SignInManager<Kullanici> oturum)
    {
        _oturum = oturum;
    }

    public IActionResult OnGet()
    {
        return RedirectToPage("/Index");
    }

    public async Task<IActionResult> OnPostAsync()
    {
        await _oturum.SignOutAsync();
        return RedirectToPage("/Index");
    }
}