using Microsoft.AspNetCore.Identity;

namespace AbonelikDefteri.Models;

public class Kullanici : IdentityUser
{
    public DateTime KayitTarihi { get; set; } = DateTime.UtcNow;
    public bool HatirlatmaKapali { get; set; }

    public int HatirlatmaGunu { get; set; } = 3;
    public string? TakvimAnahtariOzeti { get; set; }
}