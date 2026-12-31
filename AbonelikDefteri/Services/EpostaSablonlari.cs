using AbonelikDefteri.Models;

namespace AbonelikDefteri.Services;

public static class EpostaSablonlari
{
    public static EpostaMesaji Dogrulama(string alici, string baglanti)
    {
        var metin = "Abonelik Defteri hesabını açmak için e-posta adresini doğrula:\n\n"
                    + baglanti
                    + "\n\nBu bağlantı 24 saat geçerli. Hesabı sen açmadıysan bu e-postayı yok sayabilirsin.\n";

        return new EpostaMesaji(alici, "E-posta adresini doğrula", metin);
    }

    public static EpostaMesaji ZatenHesapVar(string alici, string girisBaglantisi)
    {
        var metin = "Bu e-posta adresiyle Abonelik Defteri'nde zaten bir hesap var.\n";

        if (!string.IsNullOrWhiteSpace(girisBaglantisi))
        {
            metin += "\nGiriş yapmak için:\n" + girisBaglantisi + "\n";
        }

        metin += "\nKayıt isteğini sen yapmadıysan bir şey yapman gerekmiyor.\n";

        return new EpostaMesaji(alici, "Abonelik Defteri hesabın", metin);
    }

    public static EpostaMesaji Hatirlatma(string alici, IReadOnlyList<HatirlatmaOgesi> ogeler, string ayarlarBaglantisi)
    {
        var satirlar = ogeler.Select(o =>
            $"- {o.Abonelik.Ad}: {ParaYardimcisi.Metin(o.Abonelik.FiyatKurus, o.Abonelik.ParaBirimi)}, {o.Tarih:dd.MM.yyyy} ({Etiketler.KalanGun(o.KalanGun)})");

        var metin = "Yaklaşan ödemelerin:\n\n" + string.Join("\n", satirlar) + "\n";

        if (!string.IsNullOrWhiteSpace(ayarlarBaglantisi))
        {
            metin += "\nHatırlatmaları kapatmak ya da gün sayısını değiştirmek için:\n" + ayarlarBaglantisi + "\n";
        }

        return new EpostaMesaji(alici, "Yaklaşan abonelik ödemeleri", metin);
    }
}