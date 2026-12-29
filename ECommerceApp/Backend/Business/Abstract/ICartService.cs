using Shared;
using Shared.DTOs.Cart;

namespace Business.Abstract;

public interface ICartService
{
    Task<ResponseDTO<CartResponse>> GetCartAsync(string userId, CancellationToken cancellationToken = default);

    Task<ResponseDTO<CartResponse>> AddItemAsync(string userId, CartAddItemRequest request, CancellationToken cancellationToken = default);

    Task<ResponseDTO<CartResponse>> UpdateItemAsync(string userId, CartUpdateItemRequest request, CancellationToken cancellationToken = default);

    Task<ResponseDTO<CartResponse>> RemoveItemAsync(string userId, int cartItemId, CancellationToken cancellationToken = default);
}