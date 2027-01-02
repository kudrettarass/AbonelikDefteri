using System.Threading.RateLimiting;
using AbonelikDefteri.Data;
using AbonelikDefteri.Models;
using AbonelikDefteri.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages(options =>
{
    options.Conventions.AuthorizePage("/Panel");
    options.Conventions.AuthorizeFolder("/Abonelikler");
    options.Conventions.AuthorizePage("/Ayarlar");
    options.Conventions.AuthorizePage("/Veriler");
    options.Conventions.AuthorizePage("/HesapSil");
});

var baglantiDizesi = builder.Configuration.GetConnectionString("Varsayilan") ?? "Data Source=abonelik.db";

builder.Services.AddDbContext<UygulamaDbContext>(o => o.UseSqlite(baglantiDizesi));

builder.Services
    .AddIdentity<Kullanici, IdentityRole>(options =>
    {
        options.Password.RequiredLength = 12;
        options.Password.RequiredUniqueChars = 5;
        options.Password.RequireDigit = false;
        options.Password.RequireLowercase = false;
        options.Password.RequireUppercase = false;
        options.Password.RequireNonAlphanumeric = false;

        options.User.RequireUniqueEmail = true;
        options.SignIn.RequireConfirmedEmail = true;

        options.Lockout.AllowedForNewUsers = true;
        options.Lockout.MaxFailedAccessAttempts = 5;
        options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
    })
    .AddEntityFrameworkStores<UygulamaDbContext>()
    .AddErrorDescriber<TurkceHataAciklayici>()
    .AddDefaultTokenProviders();

builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Giris";
    options.AccessDeniedPath = "/Giris";
    options.ReturnUrlParameter = "DonusAdresi";
    options.Cookie.Name = "AbonelikDefteri.Oturum";
    options.Cookie.HttpOnly = true;
    options.Cookie.SameSite = SameSiteMode.Lax;
    options.Cookie.SecurePolicy = builder.Environment.IsDevelopment()
        ? CookieSecurePolicy.SameAsRequest
        : CookieSecurePolicy.Always;
    options.ExpireTimeSpan = TimeSpan.FromHours(12);
    options.SlidingExpiration = true;
});

builder.Services.AddScoped<AboneliklerServisi>();
builder.Services.AddSingleton<ServisGorselleri>();
builder.Services.AddHttpContextAccessor();
builder.Services.AddSingleton<GelistirmeEpostaKutusu>();
builder.Services.AddScoped<BaglantiOlusturucu>();
builder.Services.AddScoped<DogrulamaEpostasiServisi>();
builder.Services.AddScoped<HatirlatmaIslemcisi>();
builder.Services.AddHostedService<HatirlatmaServisi>();

if (builder.Environment.IsDevelopment())
{
    builder.Services.AddScoped<IEpostaGondericisi, GelistirmeEpostaGondericisi>();
}
else
{
    builder.Services.Configure<EpostaAyarlari>(builder.Configuration.GetSection("Eposta"));
    builder.Services.AddScoped<IEpostaGondericisi, SmtpEpostaGondericisi>();
}


builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

    options.AddPolicy("kimlik", httpContext =>
        RateLimitPartition.GetFixedWindowLimiter(
            httpContext.Connection.RemoteIpAddress?.ToString() ?? "bilinmiyor",
            _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = 8,
                Window = TimeSpan.FromMinutes(1),
                QueueLimit = 0
            }));
    options.AddPolicy("takvim", httpContext =>
    RateLimitPartition.GetFixedWindowLimiter(
        httpContext.Connection.RemoteIpAddress?.ToString() ?? "bilinmiyor",
        _ => new FixedWindowRateLimiterOptions
        {
            PermitLimit = 60,
            Window = TimeSpan.FromMinutes(1),
            QueueLimit = 0
        }));
    options.OnRejected = async (context, iptal) =>
    {
        context.HttpContext.Response.ContentType = "text/plain; charset=utf-8";
        await context.HttpContext.Response.WriteAsync(
            "Çok fazla deneme yaptınız. Lütfen bir dakika sonra tekrar deneyin.", iptal);
    };
});

var app = builder.Build();
if (!app.Environment.IsDevelopment() && string.IsNullOrWhiteSpace(app.Configuration["Uygulama:GenelAdres"]))
{
    app.Logger.LogWarning("Uygulama:GenelAdres ayarı boş, e-postalardaki bağlantılar istek adresinden üretilecek.");
}

using (var kapsam = app.Services.CreateScope())
{
    var db = kapsam.ServiceProvider.GetRequiredService<UygulamaDbContext>();
    db.Database.Migrate();
}

// Geliştirmede sadece raporlanır, canlıda uygulanır
var cspBaslikAdi = app.Environment.IsDevelopment()
    ? "Content-Security-Policy-Report-Only"
    : "Content-Security-Policy";

var csp = "default-src 'self'; img-src 'self' data:; frame-ancestors 'none'; base-uri 'self'; form-action 'self'";

app.Use(async (context, devam) =>
{
    var baslik = context.Response.Headers;
    baslik["X-Content-Type-Options"] = "nosniff";
    baslik["X-Frame-Options"] = "DENY";
    baslik["Referrer-Policy"] = "strict-origin-when-cross-origin";
    baslik["Permissions-Policy"] = "camera=(), microphone=(), geolocation=()";
    baslik[cspBaslikAdi] = csp;
    await devam();
});

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();
app.MapRazorPages().WithStaticAssets();

app.Run();