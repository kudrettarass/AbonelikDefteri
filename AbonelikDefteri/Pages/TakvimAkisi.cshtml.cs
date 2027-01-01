using System.Text;
using AbonelikDefteri.Data;
using AbonelikDefteri.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;

namespace AbonelikDefteri.Pages;

[EnableRateLimiting("takvim")]
public class TakvimAkisiModel : PageModel
{
    private readonly UygulamaDbContext _db;

    public TakvimAkisiModel(UygulamaDbContext db)
    {
        _db = db;
    }

    public async Task<IActionResult> OnGetAsync(string anahtar)
    {
        if (!TakvimAnahtari.GecerliBicim(anahtar))
        {
            return NotFound();
        }

        var ozet = TakvimAnahtari.Ozet(anahtar);

        var kullaniciId = await _db.Users
            .Where(k => k.TakvimAnahtariOzeti == ozet && k.EmailConfirmed)
            .Select(k => k.Id)
            .FirstOrDefaultAsync();

        if (kullaniciId == null)
        {
            return NotFound();
        }

        var abonelikler = await _db.Abonelikler
            .AsNoTracking()
            .Where(a => a.KullaniciId == kullaniciId)
            .ToListAsync();

        Response.Headers.CacheControl = "no-store";
        Response.Headers["X-Robots-Tag"] = "noindex";

        var icerik = TakvimAkisiUretici.Uret(abonelikler, Zaman.Bugun(), DateTime.UtcNow);
        return Content(icerik, "text/calendar", Encoding.UTF8);
    }
}