using System.Text;
using AbonelikDefteri.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.WebUtilities;

namespace AbonelikDefteri.Services;

public class DogrulamaEpostasiServisi
{
    private readonly UserManager<Kullanici> _kullanicilar;
    private readonly IEpostaGondericisi _eposta;
    private readonly BaglantiOlusturucu _baglanti;

    public DogrulamaEpostasiServisi(UserManager<Kullanici> kullanicilar, IEpostaGondericisi eposta, BaglantiOlusturucu baglanti)
    {
        _kullanicilar = kullanicilar;
        _eposta = eposta;
        _baglanti = baglanti;
    }

    public async Task GonderAsync(Kullanici kullanici)
    {
        var kod = await _kullanicilar.GenerateEmailConfirmationTokenAsync(kullanici);
        var kodlu = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(kod));

        var yol = QueryHelpers.AddQueryString("/EpostaDogrula", new Dictionary<string, string?>
        {
            ["kullaniciId"] = kullanici.Id,
            ["kod"] = kodlu
        });

        await _eposta.GonderAsync(EpostaSablonlari.Dogrulama(kullanici.Email!, _baglanti.Mutlak(yol)));
    }
}