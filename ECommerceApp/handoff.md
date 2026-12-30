# Handoff - ECommerceApp

## Proje Özeti
- .NET 10 / C# 14 / ASP.NET Core 10 / EF Core 10 çözümü.
- Solution: `ECommerceApp.slnx`
- Backend: `Backend/{Entities,Shared,Data,Business,API}`
- Frontend: `Frontend/MVC`
- API yerelde HTTP: `http://localhost:5217`
- Scalar/OpenAPI: `http://localhost:5217/scalar`
- SQL Server Docker container, DB: `ECommerceAppDb`

## Tamamlananlar
- EF Core Code First, migration `InitialDb` uygulandı.
- Identity + JWT authentication, roller: `Admin`, `Normal`.
- Seed kullanıcılar:
  - `admin@ecommerce.com` / `Admin123!`
  - `user@ecommerce.com` / `User123!`
- Soft-delete query filter, generic repository, unit of work.
- Business servisleri: Auth, Account, Category, Product, Cart, Order, Image.
- API controller'lar: Auth, Account, Categories, Products, Carts, Orders.
- Product DTO ve servisi kategori ilişkileri (`CategoryIds`, `ProductResponse.Categories`) destekliyor.
- `CustomControllerBase` ile ortak `CreateResult` ve `GetUserId`.
- OpenAPI + Scalar yapılandırıldı; Swagger/Swashbuckle yok.
- Docker SQL Server için `compose.yaml`, `.env.example`, `.gitignore`.
- Postman collection: `ECommerceApp.postman_collection.json` (63 request, değişkenler: `serverPort`, `baseUrl`, `adminToken`, `userToken`, `emptyUserToken`).
- MVC projesi:
  - `NToastNotify 8.0.0` eklendi.
  - Cookie Authentication (`LoginPath: /Auth/Login`, `AccessDeniedPath: /Auth/AccessDenied`).
  - `HttpContextAccessor`, NToastNotify middleware.
  - Admin Area route ve default route.
  - `UseAuthentication()` açıkça `UseAuthorization()` öncesinde.

## Son Doğrulama
- Backend build: başarılı, 0 hata, 0 uyarı.
- MVC build: başarılı, 0 hata, 0 uyarı.
- API login ve admin ürün oluşturma senaryosu daha önce doğrulandı.

## Önemli Notlar
- JWT token claim'lerinde `ClaimTypes.NameIdentifier` kullanıcı ID'sini içerir.
- API'de `userId` istemciden alınmaz; `GetUserId()` ile token'dan alınır.
- Ürün oluşturma/güncelleme `multipart/form-data` ile yapılır; `CategoryIds` form alanı list olarak gönderilir.
- `ProductResponse.ImageUrl` şu an mapping'de `null` döner; image servisi mevcut ancak ürün akışına henüz bağlı değil.
- Order `GetById` ownership kontrolü yok; controller authenticated kullanıcıyı alır ama servis ownership doğrulamaz.

## Önerilen Sonraki Adımlar
1. MVC tarafında Auth, Admin Area, Product/Cart/Order controller ve view'larını implemente et.
2. API base URL'yi `appsettings.json` içindeki `ApiSettings:BaseUrl` ile tüketen `IHttpClientFactory` + DelegationHandler yapısı kur.
3. Cart ve Order akışlarını MVC üzerinden test et.
4. Cart stok kontrolü, sipariş durumu geçişleri ve image upload entegrasyonunu tamamla.
5. Gerekirse Postman collection'ı yeniden çalıştırarak tüm negative senaryoları doğrula.

## Çalıştırma
```bash
# SQL Server
docker compose up -d

# API
dotnet run --project Backend/API/API.csproj

# MVC
dotnet run --project Frontend/MVC/MVC.csproj
```