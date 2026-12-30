using Shared;
using Shared.DTOs.Order;

namespace Business.Abstract;

public interface IOrderService
{
    Task<ResponseDTO<OrderResponse>> CreateAsync(string userId, OrderCreateRequest request, CancellationToken cancellationToken = default);

    Task<ResponseDTO<OrderResponse>> CreateFromCartAsync(string userId, CancellationToken cancellationToken = default);

    Task<ResponseDTO<OrderResponse>> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<ResponseDTO<List<OrderListItemDto>>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<ResponseDTO<List<OrderListItemDto>>> GetByUserAsync(string userId, CancellationToken cancellationToken = default);

    Task<ResponseDTO<OrderResponse>> UpdateStatusAsync(OrderUpdateStatusRequest request, CancellationToken cancellationToken = default);
}