using Microsoft.AspNetCore.Http;
using Shared.DTOs.Category;

namespace Shared.DTOs.Product;

// Class tercih sebebi: IFormFile referans türü olan image alanıyla birlikte,
// güncelleme işlemlerinde resmin seçilmeyip seçildiği durumunu null ile ayırt etmek
// ve DTO'nun mutable olması gerekebileceği için class kullanıldı.
public class ProductCreateRequest
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public decimal Price { get; set; }
    public int Stock { get; set; }
    public List<int> CategoryIds { get; set; } = new();
    public IFormFile? Image { get; set; }
}

// Class tercih sebebi: Güncelleme sırasında sadece değiştirilmek istenen alanların
// gönderilmesi gerektiği için nullable alanlar ve mutable yapıyla class tercih edildi.
// IFormFile alanı mevcut resmi korumak için null bırakılabilir.
public class ProductUpdateRequest
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public decimal? Price { get; set; }
    public int? Stock { get; set; }
    public List<int>? CategoryIds { get; set; }
    public IFormFile? Image { get; set; }
}

public record ProductResponse(int Id, string Name, string? Description, decimal Price, int Stock, string? ImageUrl, ICollection<CategoryListItemDto> Categories, DateTime CreatedDate, bool IsDeleted);

public record ProductListItemDto(int Id, string Name, decimal Price, int Stock, string? ImageUrl, ICollection<CategoryListItemDto> Categories);
