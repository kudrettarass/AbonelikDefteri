namespace AbonelikDefteri.Services;

public static class Zaman
{
    // Türkiye yıl boyunca UTC+3 kullanıyor
    private static readonly TimeSpan TurkiyeFarki = TimeSpan.FromHours(3);

    public static DateOnly Bugun()
    {
        return DateOnly.FromDateTime(DateTime.UtcNow + TurkiyeFarki);
    }
    public static DateTime Simdi()
    {
        return DateTime.UtcNow + TurkiyeFarki;
    }
}