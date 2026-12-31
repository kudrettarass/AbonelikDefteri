using Microsoft.Extensions.Hosting;

namespace AbonelikDefteri.Services;

public class HatirlatmaServisi : BackgroundService
{
    private static readonly TimeSpan Aralik = TimeSpan.FromMinutes(30);

    private readonly IServiceScopeFactory _kapsamUretici;
    private readonly IHostEnvironment _ortam;
    private readonly ILogger<HatirlatmaServisi> _log;

    public HatirlatmaServisi(IServiceScopeFactory kapsamUretici, IHostEnvironment ortam, ILogger<HatirlatmaServisi> log)
    {
        _kapsamUretici = kapsamUretici;
        _ortam = ortam;
        _log = log;
    }

    protected override async Task ExecuteAsync(CancellationToken durdurma)
    {
        await Task.Yield();

        using var zamanlayici = new PeriodicTimer(Aralik);

        do
        {
            try
            {
                var saat = Zaman.Simdi().Hour;

                // Gece yarısı e-posta gitmesin diye canlıda sadece 08:00 ile 22:00 arası çalışır
                if (_ortam.IsDevelopment() || (saat >= 8 && saat < 22))
                {
                    using var kapsam = _kapsamUretici.CreateScope();
                    var islemci = kapsam.ServiceProvider.GetRequiredService<HatirlatmaIslemcisi>();
                    var sayi = await islemci.CalistirAsync(Zaman.Bugun(), durdurma);

                    if (sayi > 0)
                    {
                        _log.LogInformation("{Sayi} hatırlatma e-postası gönderildi.", sayi);
                    }
                }
            }
            catch (Exception hata) when (hata is not OperationCanceledException)
            {
                _log.LogError(hata, "Hatırlatma işi çalışırken hata oluştu.");
            }
        }
        while (await zamanlayici.WaitForNextTickAsync(durdurma));
    }
}