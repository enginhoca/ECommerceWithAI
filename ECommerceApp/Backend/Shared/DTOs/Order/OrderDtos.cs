namespace Shared.DTOs.Order;

public record OrderCreateRequest(ICollection<OrderItemCreateRequest> Items);

public record OrderItemCreateRequest(int ProductId, int Quantity);

public record OrderUpdateStatusRequest(int Id, Shared.OrderStatus Status);

public record OrderItemDto(int Id, int ProductId, string ProductName, int Quantity, decimal UnitPrice, decimal TotalPrice);

public record OrderResponse(int Id, string AppUserId, decimal TotalAmount, DateTime OrderDate, Shared.OrderStatus Status, ICollection<OrderItemDto> Items, DateTime CreatedDate, bool IsDeleted);

public record OrderListItemDto(int Id, decimal TotalAmount, DateTime OrderDate, Shared.OrderStatus Status);
