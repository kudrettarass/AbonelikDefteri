using Microsoft.AspNetCore.Identity;

namespace AbonelikDefteri.Models;

public class Kullanici : IdentityUser
{
    public DateTime KayitTarihi { get; set; } = DateTime.UtcNow;
}