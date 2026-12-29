# ECommerceApp — Devir Notu (Handoff)

## Proje Yapısı
- **Çözüm:** `ECommerceApp.slnx`
- **Framework:** .NET 10 (`net10.0`), C# 14
- **Katmanlar:** `Backend/{Entities,Shared,Data,Business,API}`, `Frontend/MVC`
- **Klasör kuralı:** `Src` klasörü kullanılmadı.

## Oluşturulan Projeler ve Referanslar
| Proje | Tür | Referanslar |
|-------|-----|-------------|
| `Backend/Entities` | Classlib | Shared |
| `Backend/Shared` | Classlib | (yok) |
| `Backend/Data` | Classlib | Entities, Shared |
| `Backend/Business` | Classlib | Data, Shared |
| `Backend/API` | Web API (`--use-controllers`) | Business, Shared |
| `Frontend/MVC` | MVC | Shared |

## NuGet Paketleri
- `Entities`: `Microsoft.Extensions.Identity.Stores` (10.0.0)
- `Shared`: `Microsoft.AspNetCore.Http.Features` (5.0.17)

## Entities Katmanı
- `IEntity` — arayüz (`Id`)
- `BaseEntity` — soyut sınıf (`Id`, `CreatedDate`, `UpdatedDate`, `IsDeleted`)
- `Category` — `BaseEntity` mirası, `ProductCategories` koleksiyonu
- `Product` — `BaseEntity` mirası, `ProductCategories` koleksiyonu
- `ProductCategory` — çoka çok join entity'si (`ProductId`, `CategoryId`, navigation property'ler)
- `AppUser` — `IdentityUser` mirası, `FirstName`, `LastName`, `Address`, `Gender`, `CreatedDate` (`DateTime.UtcNow`), `Cart` (bire bir), `Orders` (bire çok)
- `Cart` — `BaseEntity`, `AppUserId`, `AppUser` (bire bir), `CartItems`
- `CartItem` — `BaseEntity`, `CartId`, `ProductId`, `Quantity`, `UnitPrice`
- `Order` — `BaseEntity`, `AppUserId`, `AppUser`, `TotalAmount`, `OrderDate` (`DateTime.UtcNow`), `Status` (`OrderStatus.Pending`), `OrderItems`
- `OrderItem` — `BaseEntity`, `OrderId`, `ProductId`, `Quantity`, `UnitPrice`

## Shared Katmanı
- Enum'lar: `OrderStatus`, `Gender`
- `JwtConfig` — `Issuer`, `Audience`, `Secret`
- `NoContentDTO`
- `ResponseDTO<T>` — `Data`, `Message`, `[JsonIgnore] StatusCode`, `IsSuccess`; `Success()` / `Fail()` factory metotları
- `DTOs/{Auth,Category,Product,Cart,Order}` — Clean Architecture isimlendirmeyle DTO modelleri (record / class, `Dto` suffix ile okuma modelleri ayırt edildi)

## API / MVC Yapılandırması
- `API/appsettings.json` — `ConnectionStrings:DockerSqlServer`, `JwtConfig` (yer tutucu değerler)
- `API/Properties/launchSettings.json` — `launchUrl: "scalar"`
- `MVC/appsettings.json` — `ApiSettings:BaseUrl`

## Not Dosyası
- `notes.md` — Extension members (C# 14) ile ilgili not

## Build Durumu
- `dotnet build ECommerceApp.slnx` → **0 uyarı, 0 hata**

## Önemli Kurallar (AGENTS.md)
- Swagger/Swashbuckle kullanılamaz; Scalar + Microsoft.AspNetCore.OpenApi kullanılır.
- Minimal API kullanılamaz; `CustomControllerBase` türeyen Controller sınıfları.
- MVC'de `app.UseAuthentication()` `app.UseAuthorization()`'dan önce yazılır.
- JSON: `System.Text.Json` (Newtonsoft.Json yok).
- DTO'larda immutable / değer eşitliği gereken yerlerde `record`.
- EF Core Code First; SQL Server Docker container yerelde.