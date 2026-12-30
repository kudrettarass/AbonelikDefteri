using AbonelikDefteri.Models;
using AbonelikDefteri.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Globalization;

namespace AbonelikDefteri.Pages;

public class PanelModel : PageModel
{
    private const int YaklasanGun = 30;
    private const int DenemeGunu = 14;

    private readonly AboneliklerServisi _abonelikler;
    private readonly UserManager<Kullanici> _kullanicilar;

    public PanelModel(AboneliklerServisi abonelikler, UserManager<Kullanici> kullanicilar)
    {
        _abonelikler = abonelikler;
        _kullanicilar = kullanicilar;
    }

    [BindProperty(SupportsGet = true)]
    public string? Para { get; set; }

    public DateOnly Bugun { get; set; }
    public bool KayitVar { get; set; }
    public List<ParaToplami> Toplamlar { get; set; } = new();
    public List<YaklasanYenileme> Yaklasanlar { get; set; } = new();
    public string YaklasanToplamMetni { get; set; } = "";
    public List<Abonelik> DenemeUyarilari { get; set; } = new();
    public string SecilenPara { get; set; } = "TRY";
    public string HalkaMerkezi { get; set; } = "";
    public List<HalkaDilimi> Dilimler { get; set; } = new();

    public async Task OnGetAsync()
    {
        var kullaniciId = _kullanicilar.GetUserId(User)!;

        await _abonelikler.YenilemeTarihleriniGuncelleAsync(kullaniciId);
        var liste = await _abonelikler.ListeleAsync(kullaniciId);

        Bugun = Zaman.Bugun();
        KayitVar = liste.Count > 0;

        Toplamlar = OzetHesaplayici.Toplamlar(liste);
        Yaklasanlar = OzetHesaplayici.Yaklasanlar(liste, Bugun, YaklasanGun);

        var yaklasanToplamlar = OzetHesaplayici.YaklasanToplamlar(Yaklasanlar);
        YaklasanToplamMetni = string.Join(" + ", yaklasanToplamlar.Select(t => ParaYardimcisi.Metin(t.Kurus, t.ParaBirimi)));

        DenemeUyarilari = liste
            .Where(a => a.Durum == AbonelikDurumu.Aktif
                        && a.DenemeBitisi is DateOnly bitis
                        && bitis >= Bugun
                        && bitis <= Bugun.AddDays(DenemeGunu))
            .OrderBy(a => a.DenemeBitisi)
            .ToList();

        if (Toplamlar.Count == 0)
        {
            return;
        }

        SecilenPara = Toplamlar.Any(t => t.ParaBirimi == Para) ? Para! : Toplamlar[0].ParaBirimi;

        var secilen = Toplamlar.First(t => t.ParaBirimi == SecilenPara);
        HalkaMerkezi = ParaYardimcisi.Metin(secilen.AylikKurus, SecilenPara);

        var paylar = OzetHesaplayici.KategoriPaylari(liste, SecilenPara);
        double baslangic = 0;

        for (var i = 0; i < paylar.Count; i++)
        {
            var pay = paylar[i];

            Dilimler.Add(new HalkaDilimi
            {
                Ad = pay.Kategori.Metin(),
                Tutar = ParaYardimcisi.Metin(pay.AylikKurus, SecilenPara),
                Yuzde = Math.Round(pay.Yuzde).ToString("0", CultureInfo.InvariantCulture),
                Dizi = $"{Sayi(pay.Yuzde)} {Sayi(100 - pay.Yuzde)}",
                Kayma = Sayi(25 - baslangic),
                Renk = i % 8
            });

            baslangic += pay.Yuzde;
        }
    }

    private static string Sayi(double deger)
    {
        return deger.ToString("0.###", CultureInfo.InvariantCulture);
    }
}

public class HalkaDilimi
{
    public string Ad { get; set; } = "";
    public string Tutar { get; set; } = "";
    public string Yuzde { get; set; } = "";
    public string Dizi { get; set; } = "";
    public string Kayma { get; set; } = "";
    public int Renk { get; set; }
}