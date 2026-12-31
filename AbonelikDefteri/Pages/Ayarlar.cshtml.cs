using System.ComponentModel.DataAnnotations;
using AbonelikDefteri.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AbonelikDefteri.Pages;

public class AyarlarModel : PageModel
{
    private readonly UserManager<Kullanici> _kullanicilar;

    public AyarlarModel(UserManager<Kullanici> kullanicilar)
    {
        _kullanicilar = kullanicilar;
    }

    [BindProperty]
    public AyarGirdisi Girdi { get; set; } = new();

    public class AyarGirdisi
    {
        public bool HatirlatmaAcik { get; set; }

        [Range(1, 14, ErrorMessage = "Gün sayısı 1 ile 14 arasında olmalı")]
        public int HatirlatmaGunu { get; set; } = 3;
    }

    public async Task<IActionResult> OnGetAsync()
    {
        var kullanici = await _kullanicilar.GetUserAsync(User);
        if (kullanici == null)
        {
            return RedirectToPage("/Giris");
        }

        Girdi = new AyarGirdisi
        {
            HatirlatmaAcik = !kullanici.HatirlatmaKapali,
            HatirlatmaGunu = kullanici.HatirlatmaGunu
        };

        return Page();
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

        kullanici.HatirlatmaKapali = !Girdi.HatirlatmaAcik;
        kullanici.HatirlatmaGunu = Girdi.HatirlatmaGunu;
        await _kullanicilar.UpdateAsync(kullanici);

        TempData["Mesaj"] = "Ayarlar kaydedildi.";
        return RedirectToPage();
    }
}