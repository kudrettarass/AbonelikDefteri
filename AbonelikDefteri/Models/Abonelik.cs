using System.ComponentModel.DataAnnotations;

namespace AbonelikDefteri.Models;

public class Abonelik
{
    public int Id { get; set; }

    public string KullaniciId { get; set; } = "";
    public Kullanici? Kullanici { get; set; }

    [Required]
    [StringLength(80)]
    public string Ad { get; set; } = "";

    public AbonelikKategorisi Kategori { get; set; } = AbonelikKategorisi.Diger;

    // Kuruş olarak tutulur: 229,99 TL için 22999
    public long FiyatKurus { get; set; }

    [StringLength(3, MinimumLength = 3)]
    public string ParaBirimi { get; set; } = "TRY";
   
    public YenilemeDonemi Donem { get; set; } = YenilemeDonemi.Aylik;

    public DateOnly BaslangicTarihi { get; set; }
    public DateOnly SonrakiYenileme { get; set; }

    public DateOnly? DenemeBitisi { get; set; }
    public DateOnly? SonHatirlatilanYenileme { get; set; }

    [StringLength(300)]
    public string? Not { get; set; }

    public AbonelikDurumu Durum { get; set; } = AbonelikDurumu.Aktif;

    public DateTime OlusturmaTarihi { get; set; } = DateTime.UtcNow;
}