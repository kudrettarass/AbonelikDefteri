namespace AbonelikDefteri.Services;

public class BaglantiOlusturucu
{
    private readonly IConfiguration _config;
    private readonly IHttpContextAccessor _erisimci;

    public BaglantiOlusturucu(IConfiguration config, IHttpContextAccessor erisimci)
    {
        _config = config;
        _erisimci = erisimci;
    }

    public string Mutlak(string yol)
    {
        var genelAdres = _config["Uygulama:GenelAdres"];

        if (!string.IsNullOrWhiteSpace(genelAdres))
        {
            return genelAdres.TrimEnd('/') + yol;
        }

        var istek = _erisimci.HttpContext?.Request;
        if (istek != null)
        {
            return $"{istek.Scheme}://{istek.Host}{istek.PathBase}{yol}";
        }

        return "";
    }
}