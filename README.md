![Derleme ve test](https://github.com/kudrettarass/AbonelikDefteri/actions/workflows/dotnet.yml/badge.svg)
# Abonelik Defteri

Netflix, Spotify, internet gibi aboneliklerimi tek yerde takip etmek için yaptığım bir web uygulaması. ASP.NET Core Razor Pages, Entity Framework Core ve SQLite ile yazıyorum.

Hâlâ geliştirme aşamasında.

## Şu an çalışanlar

- Kayıt, giriş ve çıkış (ASP.NET Core Identity)
- Parola en az 12 karakter, 5 hatalı denemede hesap 15 dakika kilitleniyor
- Giriş ve kayıt sayfalarında istek sınırı var
- Dışarıdan hiçbir kaynak yüklenmiyor (Bootstrap yerel, sistem yazı tipi)
- Bir kullanıcı başkasının aboneliğini göremiyor, silemiyor. Bunu testlerle kontrol ediyorum

## Sırada

- Abonelik ekleme, düzenleme, silme ve yenileme tarihi hesabı
- Özet ekranı ve grafik
- Yenileme öncesi e-posta hatırlatması
- Veriyi dışa aktarma ve hesabı silme
- Canlı demo

## Çalıştırma

1. Projeyi klonlayıp Visual Studio ile açın.
2. F5 ile çalıştırın. Veritabanı ilk açılışta kendiliğinden oluşuyor.

## Bilinen eksikler

- Kayıt sırasında e-posta doğrulaması yok, bu yüzden bir e-postanın kayıtlı olup olmadığı tamamen gizlenmiş değil. E-posta aşamasında ekleyeceğim
- SQLite'ın yerel kütüphanesinde bilinen bir güvenlik uyarısı var (GHSA-2m69-gcr7-jv3q). Uygulama kullanıcıdan SQL almadığı için bastırdım, düzeltilmiş paket çıkınca güncelleyeceğim