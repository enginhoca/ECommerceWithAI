# ECommerceApp adlı .NET 10 Projesinin Kuralları

Bu proje .NET 10, C#14, ASP.NET Core 10 ve EF Core 10 ile geliştirilmektedir.
Çözüm(solution): ECommerceApp.slnx (Backend: Entities, Shared, Data, Business, API | Frontend: MVC)

Değişmez Kurallar:
- Tüm projeler .NET 10'u hedefler; tüm Microsoft.* adlı paketler 10.0.16 sürümü olacak. Paketler için bu sürümü bulamazsan, bir düşük sürümü deneyerek yükleme yapmaya devam et.
- Swagger/Swashbuckle (AddSwaggerGen, UseSwagger, UseSwaggerUI vb) KESİNLİKLE kullanma.
- OpenAPI belgesi için Microsoft.AspNetCore.OpenApi (AddOpenApi / MapOpenApi, OpenApi 3.1), görsel arayüz için Scalar.AspNetCore (MapScalarApiReference, /scalar) kullan.
- JSON için her yerde System.Text.Json kullan (Newtonsoft.Json kullanma).
- DTO tasarımlarında değişmez(immutable) ve diğer eşitliği gerektiren uygun yerlerde class yerine record kullan. 
- Veritabanı geliştirrmede EF Core ile Code First yaklaşımı kullanılır. (Database First / Scaffold önerme ve kullanma). Lokalde (yerel geliştirmede) SQL Server Docker container üzerinde çalışır. (Faz9'da Render.com servisinde çalışırken PostgreSQL'e geçiş yapılır).
- MongoDB ile loglama yapılır. Bu Faz 7'de başlar. Faz 9'da ise Atlas ile buluta geçilir. Ana SQL katmanlarına dokunmadan API içinde izole edilir. Log yazmada bir hata olması, asıl ana isteği düşürmez.
- Frontend MVC'de new HttpClient() ya da localhost URL yazma; IHttpClientFactory, DelegationHandler ve appsettings.json içinden BaseUrl kullan.
- MVC Program.cs içinde app.UseAuthentication() satırını app.UseAuthorization() satırından önce AÇIKÇA yaz.
- Minimal API (app.MapGet/MapPost/MapPut/MapDelete) KULLANMA; tüm API endpointlerini CustomControllerBase'den türeyen Controller sınıfları içinde yaz. (Not: Faz 8'deki /health endpointi hariç)
- Sadece istenen adımı üret; BİR SONRAKİ ADIMA KENDİLİĞİNDEN GEÇME.
- API ve MVC projesi yerelde geliştirilirken http protokolü ile çalışacak.
