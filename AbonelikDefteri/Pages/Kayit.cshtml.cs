using System.ComponentModel.DataAnnotations;
using AbonelikDefteri.Models;
using AbonelikDefteri.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.RateLimiting;

namespace AbonelikDefteri.Pages;

[EnableRateLimiting("kimlik")]
public class KayitModel : PageModel
{
    private readonly UserManager<Kullanici> _kullanicilar;
    private readonly DogrulamaEpostasiServisi _dogrulama;
    private readonly IEpostaGondericisi _eposta;
    private readonly BaglantiOlusturucu _baglanti;
    private readonly ILogger<KayitModel> _log;

    public KayitModel(
        UserManager<Kullanici> kullanicilar,
        DogrulamaEpostasiServisi dogrulama,
        IEpostaGondericisi eposta,
        BaglantiOlusturucu baglanti,
        ILogger<KayitModel> log)
    {
        _kullanicilar = kullanicilar;
        _dogrulama = dogrulama;
        _eposta = eposta;
        _baglanti = baglanti;
        _log = log;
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

        // Parola kuralları kayıtlı adres için de aynı uygulanır, yoksa hata mesajından hangi adreslerin kayıtlı olduğu anlaşılırdı
        var parolaHatalari = await ParolaHatalariAsync();
        if (parolaHatalari.Count > 0)
        {
            foreach (var mesaj in parolaHatalari)
            {
                ModelState.AddModelError(string.Empty, mesaj);
            }

            return Page();
        }

        var mevcut = await _kullanicilar.FindByEmailAsync(Girdi.Eposta);

        // Doğrulanmamış hesap yeni kayıtla değiştirilir, böylece başkasının belirlediği parola geçerli kalmaz
        if (mevcut != null && !mevcut.EmailConfirmed)
        {
            await _kullanicilar.DeleteAsync(mevcut);
            mevcut = null;
        }

        try
        {
            if (mevcut == null)
            {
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

                await _dogrulama.GonderAsync(kullanici);
            }
            else
            {
                await _eposta.GonderAsync(EpostaSablonlari.ZatenHesapVar(mevcut.Email!, _baglanti.Mutlak("/Giris")));
            }
        }
        catch (Exception hata) when (hata is not OperationCanceledException)
        {
            _log.LogError(hata, "Kayıt sırasında e-posta gönderilemedi.");
        }

        return RedirectToPage("/EpostaKontrol");
    }

    private async Task<List<string>> ParolaHatalariAsync()
    {
        var hatalar = new List<string>();
        var ornek = new Kullanici { UserName = Girdi.Eposta, Email = Girdi.Eposta };

        foreach (var dogrulayici in _kullanicilar.PasswordValidators)
        {
            var sonuc = await dogrulayici.ValidateAsync(_kullanicilar, ornek, Girdi.Parola);

            if (!sonuc.Succeeded)
            {
                hatalar.AddRange(sonuc.Errors.Select(e => e.Description));
            }
        }

        return hatalar.Distinct().ToList();
    }
}