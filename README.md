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
- E-posta doğrulaması. Doğrulanmamış hesapla giriş yapılamıyor, kayıtlı bir adresle tekrar kayıt olununca bile aynı cevap veriliyor, doğrulanmamış hesap yeni kayıtla değiştiriliyor
- Yenilemeden birkaç gün önce e-posta hatırlatması (arka plan servisi). Her yenileme için bir kez gönderiliyor, kullanıcı Ayarlar'dan kapatabiliyor
- Geliştirmede e-postalar uygulamanın içindeki bir gelen kutusunda görünüyor, canlıda SMTP kullanılıyor
- Abonelik ekleme, düzenleme ve silme. Fiyat kuruş olarak saklanıyor. Yenileme tarihi, ayın 31'i ve artık yıl gibi durumlar hesaba katılarak başlangıç tarihinden hesaplanıyor
- Panelde aylık ve yıllık toplam, önümüzdeki 30 günün yenilemeleri ve kategoriye göre halka grafik. Para birimleri kur çevirmeden ayrı gösteriliyor
- Verileri CSV ve JSON olarak indirme. CSV'de Excel'in formül sanabileceği hücreler etkisizleştiriliyor
- Takvim aboneliği: Google, Apple ya da Outlook takvimine eklenebilen gizli bir bağlantı. Veritabanında bağlantının kendisi değil yalnızca özeti tutuluyor
- Hesabı ve bütün verileri parolayla onaylayarak silme
- Ekleme sayfasında sık kullanılan servislerden hızlı seçim. Ad yazılınca ya da listeden seçilince kategori otomatik ayarlanıyor. Her kategorinin kendi ikonu var, istenirse `wwwroot/img/servisler` klasörüne konan logo dosyaları kullanılıyor
- Abonelik listesinde arama, kategori filtresi ve sıralama

## Sırada

- Ekran görüntüleri
- Canlı demo

## Çalıştırma

1. Projeyi klonlayıp Visual Studio ile açın.
2. F5 ile çalıştırın. Veritabanı ilk açılışta kendiliğinden oluşuyor.

## Bilinen eksikler

- SQLite'ın yerel kütüphanesinde bilinen bir güvenlik uyarısı var (GHSA-2m69-gcr7-jv3q). Uygulama kullanıcıdan SQL almadığı için bastırdım, düzeltilmiş paket çıkınca güncelleyeceğim
- Kayıt cevabı hangi adreslerin kayıtlı olduğunu gizliyor ama yanıt süresi farklı olabilir, zamanlama farkıyla anlaşılması tamamen engellenmedi
- Hatırlatma servisi tek bir sunucuda çalışacak şekilde yazıldı. Birden fazla kopya çalışırsa aynı e-posta iki kez gidebilir
- E-posta göndermek için System.Net.Mail kullanıyorum, Microsoft yeni projeler için MailKit öneriyor. İleride değiştirilebilir
 - Takvim bağlantısını bilen herkes abonelik adlarını ve fiyatlarını görebilir. Bağlantı kapatılıp yenisi oluşturulabiliyor
- Takvim aboneliği şu an sadece önümüzdeki 12 ayı kapsıyor
- Canlıda e-posta bağlantıları için `Uygulama:GenelAdres`, gönderim için `Eposta` ayarları gerekiyor
