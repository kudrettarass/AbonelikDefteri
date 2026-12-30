using AbonelikDefteri.Data;
using AbonelikDefteri.Models;
using AbonelikDefteri.Services;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace AbonelikDefteri.Tests;

public class VeriIzolasyonuTestleri : IDisposable
{
    private readonly SqliteConnection _baglanti;
    private readonly UygulamaDbContext _db;
    private readonly AboneliklerServisi _servis;

    public VeriIzolasyonuTestleri()
    {
        _baglanti = new SqliteConnection("DataSource=:memory:");
        _baglanti.Open();

        var secenekler = new DbContextOptionsBuilder<UygulamaDbContext>()
            .UseSqlite(_baglanti)
            .Options;

        _db = new UygulamaDbContext(secenekler);
        _db.Database.EnsureCreated();
        _servis = new AboneliklerServisi(_db);
    }

    public void Dispose()
    {
        _db.Dispose();
        _baglanti.Dispose();
    }

    private Kullanici KullaniciEkle(string ad)
    {
        var kullanici = new Kullanici { UserName = ad, Email = ad + "@ornek.test" };
        _db.Users.Add(kullanici);
        _db.SaveChanges();
        return kullanici;
    }

    private static Abonelik OrnekAbonelik(string ad)
    {
        return new Abonelik
        {
            Ad = ad,
            Kategori = AbonelikKategorisi.Eglence,
            FiyatKurus = 22999,
            Donem = YenilemeDonemi.Aylik,
            SonrakiYenileme = new DateOnly(2027, 1, 15)
        };
    }

    [Fact]
    public async Task Kullanici_Sadece_Kendi_Aboneliklerini_Listeler()
    {
        var ayse = KullaniciEkle("ayse");
        var mehmet = KullaniciEkle("mehmet");
        await _servis.EkleAsync(ayse.Id, OrnekAbonelik("Netflix"));
        await _servis.EkleAsync(mehmet.Id, OrnekAbonelik("Spotify"));

        var liste = await _servis.ListeleAsync(ayse.Id);

        Assert.Single(liste);
        Assert.Equal("Netflix", liste[0].Ad);
    }

    [Fact]
    public async Task Baska_Kullanicinin_Aboneligi_Bulunamaz()
    {
        var ayse = KullaniciEkle("ayse");
        var mehmet = KullaniciEkle("mehmet");
        var kayit = await _servis.EkleAsync(ayse.Id, OrnekAbonelik("Netflix"));

        var bulunan = await _servis.BulAsync(kayit.Id, mehmet.Id);

        Assert.Null(bulunan);
    }

    [Fact]
    public async Task Baska_Kullanici_Aboneligi_Silemez()
    {
        var ayse = KullaniciEkle("ayse");
        var mehmet = KullaniciEkle("mehmet");
        var kayit = await _servis.EkleAsync(ayse.Id, OrnekAbonelik("Netflix"));

        var silindi = await _servis.SilAsync(kayit.Id, mehmet.Id);

        Assert.False(silindi);
        Assert.NotNull(await _servis.BulAsync(kayit.Id, ayse.Id));
    }

    [Fact]
    public async Task Kullanici_Kendi_Aboneligini_Silebilir()
    {
        var ayse = KullaniciEkle("ayse");
        var kayit = await _servis.EkleAsync(ayse.Id, OrnekAbonelik("Netflix"));

        var silindi = await _servis.SilAsync(kayit.Id, ayse.Id);

        Assert.True(silindi);
        Assert.Empty(await _servis.ListeleAsync(ayse.Id));
    }

    [Fact]
    public async Task Ekleme_Sirasinda_Kullanici_Kimligi_Disaridan_Alinmaz()
    {
        var ayse = KullaniciEkle("ayse");
        var mehmet = KullaniciEkle("mehmet");
        var abonelik = OrnekAbonelik("Netflix");
        abonelik.KullaniciId = mehmet.Id;

        await _servis.EkleAsync(ayse.Id, abonelik);

        Assert.Single(await _servis.ListeleAsync(ayse.Id));
        Assert.Empty(await _servis.ListeleAsync(mehmet.Id));
    }

    [Fact]
    public async Task Kullanici_Silinince_Abonelikleri_Da_Silinir()
    {
        var ayse = KullaniciEkle("ayse");
        var mehmet = KullaniciEkle("mehmet");
        await _servis.EkleAsync(ayse.Id, OrnekAbonelik("Netflix"));
        await _servis.EkleAsync(ayse.Id, OrnekAbonelik("Spotify"));
        await _servis.EkleAsync(mehmet.Id, OrnekAbonelik("YouTube"));

        _db.Users.Remove(ayse);
        await _db.SaveChangesAsync();

        Assert.Equal(1, await _db.Abonelikler.CountAsync());
    }
}