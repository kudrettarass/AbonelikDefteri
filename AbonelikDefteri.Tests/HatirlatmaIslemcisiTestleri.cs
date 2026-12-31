using System.Globalization;
using AbonelikDefteri.Data;
using AbonelikDefteri.Models;
using AbonelikDefteri.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace AbonelikDefteri.Tests;

public class HatirlatmaIslemcisiTestleri : IDisposable
{
    private static readonly DateOnly Bugun = new(2027, 1, 10);

    private readonly SqliteConnection _baglanti;
    private readonly UygulamaDbContext _db;
    private readonly SahteGonderici _gonderici = new();
    private readonly HatirlatmaIslemcisi _islemci;

    public HatirlatmaIslemcisiTestleri()
    {
        _baglanti = new SqliteConnection("DataSource=:memory:");
        _baglanti.Open();

        var secenekler = new DbContextOptionsBuilder<UygulamaDbContext>()
            .UseSqlite(_baglanti)
            .Options;

        _db = new UygulamaDbContext(secenekler);
        _db.Database.EnsureCreated();

        var ayarlar = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?> { ["Uygulama:GenelAdres"] = "https://ornek.test" })
            .Build();

        var linkUretici = new BaglantiOlusturucu(ayarlar, new HttpContextAccessor());
        _islemci = new HatirlatmaIslemcisi(_db, _gonderici, linkUretici, NullLogger<HatirlatmaIslemcisi>.Instance);
    }

    public void Dispose()
    {
        _db.Dispose();
        _baglanti.Dispose();
    }

    private sealed class SahteGonderici : IEpostaGondericisi
    {
        public List<EpostaMesaji> Gonderilenler { get; } = new();
        public bool Hata { get; set; }

        public Task GonderAsync(EpostaMesaji mesaj, CancellationToken iptal = default)
        {
            if (Hata)
            {
                throw new InvalidOperationException("Gönderim hatası");
            }

            Gonderilenler.Add(mesaj);
            return Task.CompletedTask;
        }
    }

    private Kullanici KullaniciEkle(string ad, bool onayli = true, bool hatirlatmaKapali = false)
    {
        var kullanici = new Kullanici
        {
            UserName = ad,
            Email = ad + "@ornek.test",
            EmailConfirmed = onayli,
            HatirlatmaKapali = hatirlatmaKapali
        };

        _db.Users.Add(kullanici);
        _db.SaveChanges();
        return kullanici;
    }

    private Abonelik AboneligiEkle(Kullanici kullanici, string ad, string baslangic = "2027-01-12")
    {
        var tarih = DateOnly.ParseExact(baslangic, "yyyy-MM-dd", CultureInfo.InvariantCulture);

        var abonelik = new Abonelik
        {
            KullaniciId = kullanici.Id,
            Ad = ad,
            FiyatKurus = 22999,
            Donem = YenilemeDonemi.Aylik,
            BaslangicTarihi = tarih,
            SonrakiYenileme = tarih
        };

        _db.Abonelikler.Add(abonelik);
        _db.SaveChanges();
        return abonelik;
    }

    [Fact]
    public async Task Onayli_Kullaniciya_Eposta_Gonderilir_Ve_Tarih_Isaretlenir()
    {
        var ayse = KullaniciEkle("ayse");
        var netflix = AboneligiEkle(ayse, "Netflix");

        var sayi = await _islemci.CalistirAsync(Bugun);

        Assert.Equal(1, sayi);
        var mesaj = Assert.Single(_gonderici.Gonderilenler);
        Assert.Equal("ayse@ornek.test", mesaj.Alici);
        Assert.Contains("Netflix", mesaj.Metin);
        Assert.Contains("229,99", mesaj.Metin);
        Assert.Contains("https://ornek.test/Ayarlar", mesaj.Metin);

        _db.ChangeTracker.Clear();
        var kayit = await _db.Abonelikler.SingleAsync(a => a.Id == netflix.Id);
        Assert.Equal(new DateOnly(2027, 1, 12), kayit.SonHatirlatilanYenileme);
    }

    [Fact]
    public async Task Ikinci_Calistirmada_Ayni_Hatirlatma_Tekrar_Gonderilmez()
    {
        var ayse = KullaniciEkle("ayse");
        AboneligiEkle(ayse, "Netflix");

        await _islemci.CalistirAsync(Bugun);
        var ikinci = await _islemci.CalistirAsync(Bugun);

        Assert.Equal(0, ikinci);
        Assert.Single(_gonderici.Gonderilenler);
    }

    [Fact]
    public async Task Dogrulanmamis_Kullaniciya_Eposta_Gonderilmez()
    {
        var ayse = KullaniciEkle("ayse", onayli: false);
        AboneligiEkle(ayse, "Netflix");

        var sayi = await _islemci.CalistirAsync(Bugun);

        Assert.Equal(0, sayi);
        Assert.Empty(_gonderici.Gonderilenler);
    }

    [Fact]
    public async Task Hatirlatmasi_Kapali_Kullaniciya_Eposta_Gonderilmez()
    {
        var ayse = KullaniciEkle("ayse", hatirlatmaKapali: true);
        AboneligiEkle(ayse, "Netflix");

        var sayi = await _islemci.CalistirAsync(Bugun);

        Assert.Equal(0, sayi);
        Assert.Empty(_gonderici.Gonderilenler);
    }

    [Fact]
    public async Task Gonderim_Basarisiz_Olursa_Isaretlenmez_Ve_Tekrar_Denenir()
    {
        var ayse = KullaniciEkle("ayse");
        var netflix = AboneligiEkle(ayse, "Netflix");

        _gonderici.Hata = true;
        var ilk = await _islemci.CalistirAsync(Bugun);

        _db.ChangeTracker.Clear();
        var kayit = await _db.Abonelikler.SingleAsync(a => a.Id == netflix.Id);
        Assert.Equal(0, ilk);
        Assert.Null(kayit.SonHatirlatilanYenileme);

        _gonderici.Hata = false;
        var ikinci = await _islemci.CalistirAsync(Bugun);

        Assert.Equal(1, ikinci);
    }

    [Fact]
    public async Task Epostada_Baska_Kullanicinin_Abonelikleri_Gorunmez()
    {
        var ayse = KullaniciEkle("ayse");
        var mehmet = KullaniciEkle("mehmet");
        AboneligiEkle(ayse, "AyseninAboneligi");
        AboneligiEkle(mehmet, "MehmetinAboneligi");

        await _islemci.CalistirAsync(Bugun);

        var aysenin = _gonderici.Gonderilenler.Single(m => m.Alici == "ayse@ornek.test");
        Assert.Contains("AyseninAboneligi", aysenin.Metin);
        Assert.DoesNotContain("MehmetinAboneligi", aysenin.Metin);
    }
}