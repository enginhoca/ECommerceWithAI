# ECommerceApp Yol Haritası

Bu yol haritası, mimari inceleme raporundaki tespitleri uygulanabilir ve takip edilebilir iş maddelerine dönüştürür.

## Durum Göstergeleri
- `[ ]` Yapılacak
- `[~]` Devam ediyor
- `[x]` Tamamlandı
- Öncelik: `Kritik`, `Yüksek`, `Orta`, `Düşük`

## Faz 1 - Güvenlik ve Yetkilendirme

| # | Öncelik | Durum | Başlık | Açıklama | Kabul Kriteri |
|---|---|---|---|---|---|
| 1 | Kritik | [ ] | JWT secret'ı secret store'a taşı | `appsettings.json` içindeki açık metin secret kaldırılmalı; environment variable / user secrets / vault kullanılmalı. | Production config'de secret bulunmaz; API startup'ta secret varlığı ve minimum uzunluk kontrol edilir. |
| 2 | Kritik | [ ] | Sipariş ownership kontrolü ekle | `OrdersController.GetById` yalnızca sipariş sahibi veya admin erişebilmeli. | Başka kullanıcıya ait sipariş ID ile `403/404` döner; admin erişebilir. |
| 3 | Kritik | [ ] | Sipariş durum geçiş kuralları ekle | `UpdateStatus` için geçerli statü geçişleri tanımlanmalı (`Pending -> Processing -> Shipped -> Delivered`; `Cancelled` kuralları). | Geçersiz geçiş `400` döner ve DB güncellenmez. |
| 4 | Kritik | [ ] | Admin endpoint rol eşleşmesini doğrula | MVC admin alanı ve API admin endpoint'leri aynı rol claim'i ile çalışmalı. | Admin kullanıcı ile admin panel ve admin API çağrıları başarılı; normal kullanıcı `403` alır. |
| 5 | Yüksek | [ ] | Rate limiting ve temel güvenlik başlıkları ekle | API için rate limit, request size limit, security headers yapılandırılmalı. | Aşırı istek `429` döner; temel güvenlik başlıkları response'ta bulunur. |

## Faz 2 - Kimlik Doğrulama ve Token Yaşam Döngüsü

| # | Öncelik | Durum | Başlık | Açıklama | Kabul Kriteri |
|---|---|---|---|---|---|
| 6 | Kritik | [ ] | Refresh token akışı tasarla | Kısa ömürlü access token + refresh token modeli eklenmeli. | Login/register refresh token döner; refresh endpoint yeni access token üretir. |
| 7 | Kritik | [ ] | Token süresi dolma handling ekle | Frontend `IApiClient` 401 aldığında refresh denemeli veya logout yapmalı. | Süresi dolmuş token ile API çağrısında kullanıcı yeniden login'e yönlendirilir veya sessizce yenilenir. |
| 8 | Yüksek | [ ] | MVC cookie/JWT süre uyumsuzluğunu gider | Cookie expiration ile JWT expiration uyumlu olmalı. | JWT süresi dolunca MVC oturumu da sonlanır veya refresh yapılır. |
| 9 | Orta | [ ] | AuthHeaderHandler testlerini ekle | Cookie properties'ten token okuma ve Bearer header ekleme senaryoları test edilmeli. | Geçerli token varsa header eklenir; yoksa header eklenmez ve 401 alınır. |

## Faz 3 - İş Kuralları ve Veri Bütünlüğü

| # | Öncelik | Durum | Başlık | Açıklama | Kabul Kriteri |
|---|---|---|---|---|---|
| 10 | Kritik | [ ] | CartService.UpdateItemAsync stok kontrolü ekle | Miktar güncellenirken ürün stoğu kontrol edilmeli. | Stoktan fazla miktar `400` döner ve sepet güncellenmez. |
| 11 | Yüksek | [ ] | Sipariş stok düşümü transaction yönetimi doğrula | `CreateAsync` ve cart temizleme aynı transaction içinde atomik olmalı. | Stok yetersizse ne stok ne sipariş ne sepet değişir. |
| 12 | Yüksek | [ ] | Soft delete sonrası ilişkili veri yönetimi ekle | Kategori soft delete edildiğinde ürünlerin durumu ve filtreleme gözden geçirilmeli. | Silinmiş kategoriye ait ürünler listeleme/filtrelemede beklenen şekilde davranır. |
| 13 | Orta | [ ] | Ürün/kategori validasyonlarını güçlendir | Boş ad, negatif fiyat/stok, geçersiz kategori ID gibi durumlar kontrol edilmeli. | Geçersiz istekler `400` döner ve anlamlı mesaj içerir. |
| 14 | Orta | [ ] | Ürün görseli yükleme hatasını kullanıcıya bildir | ImageService hata dönerse ProductService bu hatayı response'a yansıtmalı. | Geçersiz uzantı yüklemede `400` ve hata mesajı döner. |

## Faz 4 - API Tasarımı ve Performans

| # | Öncelik | Durum | Başlık | Açıklama | Kabul Kriteri |
|---|---|---|---|---|---|
| 15 | Yüksek | [ ] | Ürün listesine pagination/filtreleme ekle | `GetAll` veya `filter` endpoint'i sayfalama ve arama parametreleri desteklemeli. | `page`, `pageSize`, `search`, `categoryId` ile filtrelenmiş sonuç döner. |
| 16 | Orta | [ ] | Sipariş listesi için pagination ekle | Admin ve kullanıcı sipariş listeleri sayfalama desteklemeli. | Büyük veri setinde response boyutu kontrol altında kalır. |
| 17 | Orta | [ ] | API response hata standardını merkezileştir | `IApiClient` ve MVC tarafında hata yönetimi ortak helper ile yapılmalı. | 401/403/404/400 durumlarında tutarlı kullanıcı mesajı gösterilir. |
| 18 | Düşük | [ ] | Ürün görseli için CDN/blob storage desteği planla | Lokal `wwwroot/images` yerine production'da blob/CDN kullanılmalı. | Görsel URL production ortamında CDN üzerinden döner. |

## Faz 5 - Loglama ve Gözlemlenebilirlik

| # | Öncelik | Durum | Başlık | Açıklama | Kabul Kriteri |
|---|---|---|---|---|---|
| 19 | Kritik | [ ] | MongoDB logging fazını implement et | API request/response/error logları MongoDB'ye izole servis ile yazılmalı. | Log yazma hatası ana isteği düşürmez. |
| 20 | Yüksek | [ ] | LogsController ve admin log ekranı ekle | Admin rolü ile log görüntüleme endpoint'i ve MVC ekranı eklenmeli. | Sadece admin logları görebilir; normal kullanıcı `403` alır. |
| 21 | Orta | [ ] | Health endpoint ekle | Faz 8 için `/health` endpoint'i implement edilmeli. | Liveness/readiness kontrolleri çalışır. |
| 22 | Düşük | [ ] | Correlation ID ve structured logging ekle | İstekler arası izlenebilirlik için correlation ID kullanılmalı. | Log kayıtları correlation ID ile ilişkilendirilebilir. |

## Faz 6 - Frontend ve Kullanıcı Deneyimi

| # | Öncelik | Durum | Başlık | Açıklama | Kabul Kriteri |
|---|---|---|---|---|---|
| 23 | Yüksek | [ ] | NToastNotify/Newtonsoft bağımlılığını çöz | NToastNotify 8.0.0'ın gizli Newtonsoft bağımlılığı güvenlik uyarısı üretiyor. Hafif System.Text.Json tabanlı toast veya güncel paket tercih edilmeli. | `NU1903` uyarısı kalmaz ve JSON kuralı korunur. |
| 24 | Orta | [ ] | Admin panel CRUD formlarını tamamla | Ürün/kategori ekleme/güncelleme formları validasyon ve kullanıcı dostu hata mesajları ile güçlendirilmeli. | Geçersiz form gönderiminde alan bazlı hata gösterilir. |
| 25 | Orta | [ ] | Sepet ve sipariş ekranlarını geliştir | Sepet miktar güncelleme, stok uyarısı, sipariş detay ve durum görünümü iyileştirilmeli. | Kullanıcı sepet/sipariş akışını hatasız tamamlayabilir. |
| 26 | Düşük | [ ] | Ana menü ve component yapılarını test et | TopBar, NavBar, Footer, CategoriesMenu, ShoppingCart component'leri farklı oturum durumlarında test edilmeli. | Giriş/çıkış/admin durumlarında menü doğru render edilir. |

## Faz 7 - Test ve Kalite

| # | Öncelik | Durum | Başlık | Açıklama | Kabul Kriteri |
|---|---|---|---|---|---|
| 27 | Kritik | [ ] | Unit test projesi oluştur | Servis katmanı için xUnit/NUnit test projesi eklenmeli. | `dotnet test` ile servis testleri çalışır. |
| 28 | Yüksek | [ ] | AutoMapper mapping testleri ekle | `ProductProfile`, `OrderProfile`, `CartProfile` mapping'leri test edilmeli. | Record constructor mapping'leri dahil tüm mapping testleri geçer. |
| 29 | Yüksek | [ ] | API integration testleri ekle | Auth, Product, Cart, Order akışları için integration test yazılmalı. | Kritik endpoint'ler için başarılı ve hata senaryoları otomatik doğrulanır. |
| 30 | Orta | [ ] | Build/lint/typecheck komutlarını dokümante et | `AGENTS.md` veya README içinde standart komutlar belirtilmeli. | Yeni geliştirici tek komutla build/test çalıştırabilir. |

## Faz 8 - Production Hazırlığı

| # | Öncelik | Durum | Başlık | Açıklama | Kabul Kriteri |
|---|---|---|---|---|---|
| 31 | Yüksek | [ ] | PostgreSQL geçiş planını hazırla | Faz 9 için SQL Server'dan PostgreSQL'e geçiş migration stratejisi oluşturulmalı. | Migration ve connection string değişiklikleri dokümante edilir. |
| 32 | Orta | [ ] | Render.com deployment yapılandırması ekle | Production deployment, environment variable ve health check ayarları hazırlanmalı. | Uygulama Render üzerinde ayağa kalkar ve health check geçer. |
| 33 | Düşük | [ ] | CI pipeline ekle | Build, test ve güvenlik taraması otomatikleştirilmeli. | PR'larda build/test otomatik çalışır. |

## Takip Notları
- Her madde tamamlandığında durum `[x]` olarak güncellenmeli.
- Kritik maddeler tamamlanmadan production deploy yapılmamalı.
- Security ve authorization değişikliklerinde regression test zorunlu olmalı.
- Yeni iş maddeleri bu dosyaya eklenerek yol haritası güncel tutulmalı.