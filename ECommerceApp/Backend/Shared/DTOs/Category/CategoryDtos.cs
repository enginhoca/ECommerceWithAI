namespace Shared.DTOs.Category;

public record CategoryCreateRequest(string Name, string? Description);

public record CategoryUpdateRequest(int Id, string Name, string? Description);

public record CategoryResponse(int Id, string Name, string? Description, DateTime CreatedDate, bool IsDeleted);

public record CategoryListItemDto(int Id, string Name, string? Description);
