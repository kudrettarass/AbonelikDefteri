using AbonelikDefteri.Services;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace AbonelikDefteri.Models;

public static class Etiketler
{
    public static string Metin(this AbonelikKategorisi kategori) => kategori switch
    {
        AbonelikKategorisi.Eglence => "Eğlence",
        AbonelikKategorisi.Muzik => "Müzik",
        AbonelikKategorisi.Yazilim => "Yazılım",
        AbonelikKategorisi.Haber => "Haber",
        AbonelikKategorisi.Egitim => "Eğitim",
        AbonelikKategorisi.Saglik => "Sağlık",
        AbonelikKategorisi.Alisveris => "Alışveriş",
        _ => "Diğer"
    };

    public static string Metin(this YenilemeDonemi donem) => donem switch
    {
        YenilemeDonemi.Haftalik => "Haftalık",
        YenilemeDonemi.Aylik => "Aylık",
        YenilemeDonemi.UcAylik => "3 aylık",
        YenilemeDonemi.Yillik => "Yıllık",
        _ => donem.ToString()
    };

    public static string Metin(this AbonelikDurumu durum) => durum switch
    {
        AbonelikDurumu.Aktif => "Aktif",
        AbonelikDurumu.Duraklatildi => "Duraklatıldı",
        AbonelikDurumu.Iptal => "İptal",
        _ => durum.ToString()
    };

    public static string Sinif(this AbonelikDurumu durum) => durum switch
    {
        AbonelikDurumu.Aktif => "etiket etiket-aktif",
        AbonelikDurumu.Duraklatildi => "etiket etiket-duraklatildi",
        _ => "etiket etiket-iptal"
    };

    public static string KalanGun(int kalan) => kalan switch
    {
        <= 0 => "Bugün",
        1 => "Yarın",
        _ => $"{kalan} gün sonra"
    };

    public static List<SelectListItem> Kategoriler()
    {
        return Enum.GetValues<AbonelikKategorisi>()
            .Select(k => new SelectListItem(k.Metin(), k.ToString()))
            .ToList();
    }

    public static List<SelectListItem> Donemler()
    {
        return Enum.GetValues<YenilemeDonemi>()
            .Select(d => new SelectListItem(d.Metin(), d.ToString()))
            .ToList();
    }

    public static List<SelectListItem> Durumlar()
    {
        return Enum.GetValues<AbonelikDurumu>()
            .Select(d => new SelectListItem(d.Metin(), d.ToString()))
            .ToList();
    }

    public static List<SelectListItem> ParaBirimleri()
    {
        return ParaYardimcisi.Desteklenen
            .Select(p => new SelectListItem(p, p))
            .ToList();
    }
}