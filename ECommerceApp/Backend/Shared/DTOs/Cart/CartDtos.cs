namespace Shared.DTOs.Cart;

public record CartAddItemRequest(int ProductId, int Quantity);

public record CartUpdateItemRequest(int CartItemId, int Quantity);

public record CartItemDto(int Id, int ProductId, string ProductName, int Quantity, decimal UnitPrice, decimal TotalPrice);

public record CartResponse(string AppUserId, ICollection<CartItemDto> Items, decimal TotalAmount);
