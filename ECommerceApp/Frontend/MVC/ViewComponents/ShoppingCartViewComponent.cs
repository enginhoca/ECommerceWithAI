using Microsoft.AspNetCore.Mvc;
using Shared;
using Shared.DTOs.Cart;
using Frontend.MVC.Services;

namespace MVC.ViewComponents;

public class ShoppingCartViewComponent : ViewComponent
{
    private readonly IApiClient _apiClient;

    public ShoppingCartViewComponent(IApiClient apiClient)
    {
        _apiClient = apiClient;
    }

    public async Task<IViewComponentResult> InvokeAsync(CancellationToken cancellationToken = default)
    {
        if (HttpContext.User?.Identity?.IsAuthenticated != true)
        {
            return View(new Shared.DTOs.Cart.CartResponse(string.Empty, new List<Shared.DTOs.Cart.CartItemDto>(), 0m));
        }

        try
        {
            var response = await _apiClient.GetAsync<ResponseDTO<CartResponse>>("/api/carts", cancellationToken);
            return View(response?.Data ?? new Shared.DTOs.Cart.CartResponse(string.Empty, new List<Shared.DTOs.Cart.CartItemDto>(), 0m));
        }
        catch (HttpRequestException)
        {
            return View(new Shared.DTOs.Cart.CartResponse(string.Empty, new List<Shared.DTOs.Cart.CartItemDto>(), 0m));
        }
    }
}
