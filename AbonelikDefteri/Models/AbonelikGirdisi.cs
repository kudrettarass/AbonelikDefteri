using System.ComponentModel.DataAnnotations;
using AbonelikDefteri.Services;

namespace AbonelikDefteri.Models;

public class AbonelikGirdisi
{
    [Required(ErrorMessage = "Ad gerekli")]
    [StringLength(80, ErrorMessage = "Ad en fazla 80 karakter olabilir")]
    public string Ad { get; set; } = "";

    [EnumDataType(typeof(AbonelikKategorisi), ErrorMessage = "Geçerli bir kategori seçin")]
    public AbonelikKategorisi Kategori { get; set; } = AbonelikKategorisi.Diger;

    [Required(ErrorMessage = "Fiyat gerekli")]
    [FiyatBicimi]
    public string Fiyat { get; set; } = "";

    [Required(ErrorMessage = "Para birimi gerekli")]
    [RegularExpression("^(TRY|USD|EUR|GBP)$", ErrorMessage = "Geçerli bir para birimi seçin")]
    public string ParaBirimi { get; set; } = "TRY";

    [EnumDataType(typeof(YenilemeDonemi), ErrorMessage = "Geçerli bir dönem seçin")]
    public YenilemeDonemi Donem { get; set; } = YenilemeDonemi.Aylik;

    [Required(ErrorMessage = "Ödeme tarihi gerekli")]
    [MakulTarih]
    public DateOnly? BaslangicTarihi { get; set; }

    [MakulTarih]
    public DateOnly? DenemeBitisi { get; set; }

    [StringLength(300, ErrorMessage = "Not en fazla 300 karakter olabilir")]
    public string? Not { get; set; }

    [EnumDataType(typeof(AbonelikDurumu), ErrorMessage = "Geçerli bir durum seçin")]
    public AbonelikDurumu Durum { get; set; } = AbonelikDurumu.Aktif;
}