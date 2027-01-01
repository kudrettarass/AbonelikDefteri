using System.Text;
using AbonelikDefteri.Models;
using AbonelikDefteri.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AbonelikDefteri.Pages;

public class VerilerModel : PageModel
{
    private readonly AboneliklerServisi _abonelikler;
    private readonly UserManager<Kullanici> _kullanicilar;
    private readonly BaglantiOlusturucu _baglanti;

    public VerilerModel(
        AboneliklerServisi abonelikler,
        UserManager<Kullanici> kullanicilar,
        BaglantiOlusturucu baglanti)
    {
        _abonelikler = abonelikler;
        _kullanicilar = kullanicilar;
        _baglanti = baglanti;
    }

    public bool TakvimVar { get; set; }
    public string? YeniBaglanti { get; set; }
    public string? Mesaj { get; set; }

    public async Task<IActionResult> OnGetAsync()
    {
        var kullanici = await _kullanicilar.GetUserAsync(User);
        if (kullanici == null)
        {
            return RedirectToPage("/Giris");
        }

        TakvimVar = kullanici.TakvimAnahtariOzeti != null;
        return Page();
    }

    public async Task<IActionResult> OnPostCsvAsync()
    {
        var liste = await ListeAsync();
        var icerik = VeriDisaAktarici.Csv(liste);
        var bayt = Encoding.UTF8.GetPreamble().Concat(Encoding.UTF8.GetBytes(icerik)).ToArray();

        return File(bayt, "text/csv; charset=utf-8", "abonelikler.csv");
    }

    public async Task<IActionResult> OnPostJsonAsync()
    {
        var liste = await ListeAsync();
        var icerik = VeriDisaAktarici.Json(liste, DateTime.UtcNow);

        return File(Encoding.UTF8.GetBytes(icerik), "application/json", "abonelikler.json");
    }

    public async Task<IActionResult> OnPostTakvimOlusturAsync()
    {
        var kullanici = await _kullanicilar.GetUserAsync(User);
        if (kullanici == null)
        {
            return RedirectToPage("/Giris");
        }

        var anahtar = TakvimAnahtari.Uret();
        kullanici.TakvimAnahtariOzeti = TakvimAnahtari.Ozet(anahtar);
        await _kullanicilar.UpdateAsync(kullanici);

        TakvimVar = true;
        YeniBaglanti = _baglanti.Mutlak("/TakvimAkisi/" + anahtar);
        return Page();
    }

    public async Task<IActionResult> OnPostTakvimKapatAsync()
    {
        var kullanici = await _kullanicilar.GetUserAsync(User);
        if (kullanici == null)
        {
            return RedirectToPage("/Giris");
        }

        kullanici.TakvimAnahtariOzeti = null;
        await _kullanicilar.UpdateAsync(kullanici);

        TakvimVar = false;
        Mesaj = "Takvim bağlantısı kapatıldı. Eski bağlantı artık çalışmıyor.";
        return Page();
    }

    private async Task<List<Abonelik>> ListeAsync()
    {
        var kullaniciId = _kullanicilar.GetUserId(User)!;
        return await _abonelikler.ListeleAsync(kullaniciId);
    }
}