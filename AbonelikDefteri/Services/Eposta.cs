using System.Net;
using System.Net.Mail;
using System.Text;
using Microsoft.Extensions.Options;

namespace AbonelikDefteri.Services;

public record EpostaMesaji(string Alici, string Konu, string Metin);

public record KutudakiEposta(DateTime Zaman, EpostaMesaji Mesaj);

public interface IEpostaGondericisi
{
    Task GonderAsync(EpostaMesaji mesaj, CancellationToken iptal = default);
}

public class EpostaAyarlari
{
    public string Sunucu { get; set; } = "";
    public int Port { get; set; } = 587;
    public string KullaniciAdi { get; set; } = "";
    public string Sifre { get; set; } = "";
    public string Gonderen { get; set; } = "";
    public string GonderenAdi { get; set; } = "Abonelik Defteri";
}

public class GelistirmeEpostaKutusu
{
    private readonly List<KutudakiEposta> _kayitlar = new();
    private readonly object _kilit = new();

    public void Ekle(EpostaMesaji mesaj)
    {
        lock (_kilit)
        {
            _kayitlar.Insert(0, new KutudakiEposta(DateTime.Now, mesaj));

            if (_kayitlar.Count > 50)
            {
                _kayitlar.RemoveRange(50, _kayitlar.Count - 50);
            }
        }
    }

    public List<KutudakiEposta> Liste()
    {
        lock (_kilit)
        {
            return _kayitlar.ToList();
        }
    }
}

public class GelistirmeEpostaGondericisi : IEpostaGondericisi
{
    private readonly GelistirmeEpostaKutusu _kutu;
    private readonly ILogger<GelistirmeEpostaGondericisi> _log;

    public GelistirmeEpostaGondericisi(GelistirmeEpostaKutusu kutu, ILogger<GelistirmeEpostaGondericisi> log)
    {
        _kutu = kutu;
        _log = log;
    }

    public Task GonderAsync(EpostaMesaji mesaj, CancellationToken iptal = default)
    {
        _kutu.Ekle(mesaj);
        _log.LogInformation("Geliştirme e-posta kutusuna bir mesaj eklendi: {Konu}", mesaj.Konu);
        return Task.CompletedTask;
    }
}

public class SmtpEpostaGondericisi : IEpostaGondericisi
{
    private readonly EpostaAyarlari _ayarlar;

    public SmtpEpostaGondericisi(IOptions<EpostaAyarlari> ayarlar)
    {
        _ayarlar = ayarlar.Value;
    }

    public async Task GonderAsync(EpostaMesaji mesaj, CancellationToken iptal = default)
    {
        if (string.IsNullOrWhiteSpace(_ayarlar.Sunucu) || string.IsNullOrWhiteSpace(_ayarlar.Gonderen))
        {
            throw new InvalidOperationException("E-posta ayarları (Eposta:Sunucu ve Eposta:Gonderen) yapılandırılmamış.");
        }

        using var posta = new MailMessage
        {
            From = new MailAddress(_ayarlar.Gonderen, _ayarlar.GonderenAdi),
            Subject = mesaj.Konu,
            Body = mesaj.Metin,
            IsBodyHtml = false,
            BodyEncoding = Encoding.UTF8,
            SubjectEncoding = Encoding.UTF8
        };

        posta.To.Add(mesaj.Alici);

        using var istemci = new SmtpClient(_ayarlar.Sunucu, _ayarlar.Port)
        {
            EnableSsl = true,
            Credentials = new NetworkCredential(_ayarlar.KullaniciAdi, _ayarlar.Sifre)
        };

        await istemci.SendMailAsync(posta, iptal);
    }
}