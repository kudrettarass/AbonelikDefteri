using System.Text.RegularExpressions;
using AbonelikDefteri.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Hosting;

namespace AbonelikDefteri.Pages.Gelistirme;

public class EpostaModel : PageModel
{
    private static readonly Regex BaglantiDeseni = new(@"https?://\S+", RegexOptions.Compiled);

    private readonly GelistirmeEpostaKutusu _kutu;
    private readonly IHostEnvironment _ortam;

    public EpostaModel(GelistirmeEpostaKutusu kutu, IHostEnvironment ortam)
    {
        _kutu = kutu;
        _ortam = ortam;
    }

    public List<GelenEposta> Kayitlar { get; set; } = new();

    public IActionResult OnGet()
    {
        if (!_ortam.IsDevelopment())
        {
            return NotFound();
        }

        Kayitlar = _kutu.Liste()
            .Select(k => new GelenEposta
            {
                Zaman = k.Zaman,
                Alici = k.Mesaj.Alici,
                Konu = k.Mesaj.Konu,
                Metin = k.Mesaj.Metin,
                Baglantilar = BaglantiDeseni.Matches(k.Mesaj.Metin).Select(m => m.Value).ToList()
            })
            .ToList();

        return Page();
    }
}

public class GelenEposta
{
    public DateTime Zaman { get; set; }
    public string Alici { get; set; } = "";
    public string Konu { get; set; } = "";
    public string Metin { get; set; } = "";
    public List<string> Baglantilar { get; set; } = new();
}