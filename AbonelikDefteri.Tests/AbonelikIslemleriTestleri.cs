using AbonelikDefteri.Data;
using AbonelikDefteri.Models;
using AbonelikDefteri.Services;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace AbonelikDefteri.Tests;

public class AbonelikIslemleriTestleri : IDisposable
{
    private readonly SqliteConnection _baglanti;
    private readonly UygulamaDbContext _db;
    private readonly AboneliklerServisi _servis;

    public AbonelikIslemleriTestleri()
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

    private static AbonelikGirdisi OrnekGirdi(string ad = "Netflix")
    {
        return new AbonelikGirdisi
        {
            Ad = ad,
            Kategori = AbonelikKategorisi.Eglence,
            Fiyat = "229,99",
            ParaBirimi = "TRY",
            Donem = YenilemeDonemi.Aylik,
            BaslangicTarihi = Zaman.Bugun().AddDays(-45)
        };
    }

    [Fact]
    public async Task Fiyat_Kurus_Olarak_Saklanir()
    {
        var ayse = KullaniciEkle("ayse");

        var kayit = await _servis.EkleAsync(ayse.Id, OrnekGirdi());

        Assert.Equal(22999L, kayit.FiyatKurus);
    }

    [Fact]
    public async Task Ekleme_Sonraki_Yenilemeyi_Bugunden_Sonraya_Koyar()
    {
        var ayse = KullaniciEkle("ayse");

        var kayit = await _servis.EkleAsync(ayse.Id, OrnekGirdi());

        var beklenen = YenilemeHesaplayici.SonrakiYenileme(kayit.BaslangicTarihi, kayit.Donem, Zaman.Bugun());
        Assert.True(kayit.SonrakiYenileme >= Zaman.Bugun());
        Assert.Equal(beklenen, kayit.SonrakiYenileme);
    }

    [Fact]
    public async Task Kullanici_Kendi_Aboneligini_Guncelleyebilir()
    {
        var ayse = KullaniciEkle("ayse");
        var kayit = await _servis.EkleAsync(ayse.Id, OrnekGirdi());

        var girdi = OrnekGirdi("Spotify");
        girdi.Fiyat = "10,00";
        var guncellendi = await _servis.GuncelleAsync(kayit.Id, ayse.Id, girdi);

        _db.ChangeTracker.Clear();
        var yeni = await _servis.BulAsync(kayit.Id, ayse.Id);

        Assert.True(guncellendi);
        Assert.Equal("Spotify", yeni!.Ad);
        Assert.Equal(1000L, yeni.FiyatKurus);
    }

    [Fact]
    public async Task Baska_Kullanici_Aboneligi_Guncelleyemez()
    {
        var ayse = KullaniciEkle("ayse");
        var mehmet = KullaniciEkle("mehmet");
        var kayit = await _servis.EkleAsync(ayse.Id, OrnekGirdi("Netflix"));

        var guncellendi = await _servis.GuncelleAsync(kayit.Id, mehmet.Id, OrnekGirdi("Degistirildi"));

        _db.ChangeTracker.Clear();
        var asil = await _servis.BulAsync(kayit.Id, ayse.Id);

        Assert.False(guncellendi);
        Assert.Equal("Netflix", asil!.Ad);
    }

    [Fact]
    public async Task Gecmis_Yenileme_Tarihleri_Ilerletilir()
    {
        var ayse = KullaniciEkle("ayse");
        var bugun = Zaman.Bugun();

        var kayit = await _servis.EkleAsync(ayse.Id, new Abonelik
        {
            Ad = "Eski",
            FiyatKurus = 1000,
            Donem = YenilemeDonemi.Aylik,
            BaslangicTarihi = bugun.AddDays(-75),
            SonrakiYenileme = bugun.AddDays(-5)
        });

        await _servis.YenilemeTarihleriniGuncelleAsync(ayse.Id);

        _db.ChangeTracker.Clear();
        var guncel = await _servis.BulAsync(kayit.Id, ayse.Id);

        Assert.True(guncel!.SonrakiYenileme >= bugun);
    }

    [Fact]
    public async Task Iptal_Edilen_Abonelik_Icin_Tarih_Ilerletilmez()
    {
        var ayse = KullaniciEkle("ayse");
        var bugun = Zaman.Bugun();
        var eskiTarih = bugun.AddDays(-5);

        var kayit = await _servis.EkleAsync(ayse.Id, new Abonelik
        {
            Ad = "Eski",
            FiyatKurus = 1000,
            Donem = YenilemeDonemi.Aylik,
            BaslangicTarihi = bugun.AddDays(-75),
            SonrakiYenileme = eskiTarih,
            Durum = AbonelikDurumu.Iptal
        });

        await _servis.YenilemeTarihleriniGuncelleAsync(ayse.Id);

        _db.ChangeTracker.Clear();
        var guncel = await _servis.BulAsync(kayit.Id, ayse.Id);

        Assert.Equal(eskiTarih, guncel!.SonrakiYenileme);
    }
}