# ECommerceApp - Genel Notlar

## Extension Members (C# 14)

- Extension members, mevcut tiplere miras zorunluluğu olmadan yeni üye eklemeyi sağlar.
- Bu projede `Shared` katmanındaki `ResponseDTO<T>` gibi DTO tipleri için ortak işlemler (DTO dönüşümleri, validasyon yardımcıları, metadata ekleme vb.) extension member olarak eklenebilir.
- Böylece mevcut tipler değişmeden işlevsellik genişletilir ve kod tekrarı azalır.
- Örneğin `ResponseDTO<T>` için bir `MapFrom<TSource>` veya `ToFail()` gibi extension member yazılabilir.
- Not: Extension members, C# 14 ( .NET 10) ile gelen preview/experimental bir özelliktir; kullanmadan önce derleyici desteği ve `--langversion preview` ayarı kontrol edilmelidir.



- User Data:
    admin@ecommerce.com / Admin123!
    user@ecommerce.com / User123!
