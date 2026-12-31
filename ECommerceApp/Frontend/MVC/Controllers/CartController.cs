using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shared;
using Shared.DTOs.Cart;
using Frontend.MVC.Services;

namespace MVC.Controllers;

[Authorize]
public class CartController : Controller
{
    private readonly IApiClient _apiClient;

    public CartController(IApiClient apiClient)
    {
        _apiClient = apiClient;
    }

    public async Task<IActionResult> Index(CancellationToken cancellationToken = default)
    {
        var cart = await _apiClient.GetAsync<ResponseDTO<CartResponse>>("/api/carts", cancellationToken);
        return View(cart?.Data);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Add(int productId, int quantity = 1, CancellationToken cancellationToken = default)
    {
        try
        {
            await _apiClient.PostAsync<CartAddItemRequest, ResponseDTO<CartResponse>>(
                "/api/carts/items", new CartAddItemRequest(productId, quantity), cancellationToken);
        }
        catch (HttpRequestException ex)
        {
            TempData["Error"] = ParseApiMessage(ex.Message);
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Update(int cartItemId, int quantity, CancellationToken cancellationToken = default)
    {
        try
        {
            await _apiClient.PutAsync<CartUpdateItemRequest, ResponseDTO<CartResponse>>(
                "/api/carts/items", new CartUpdateItemRequest(cartItemId, quantity), cancellationToken);
        }
        catch (HttpRequestException ex)
        {
            TempData["Error"] = ParseApiMessage(ex.Message);
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Remove(int cartItemId, CancellationToken cancellationToken = default)
    {
        try
        {
            await _apiClient.DeleteAsync($"/api/carts/items/{cartItemId}", cancellationToken);
        }
        catch (HttpRequestException ex)
        {
            TempData["Error"] = ParseApiMessage(ex.Message);
        }

        return RedirectToAction(nameof(Index));
    }
    private static string ParseApiMessage(string message)
    {
        try
        {
            using var document = System.Text.Json.JsonDocument.Parse(message);
            if (document.RootElement.TryGetProperty("message", out var messageElement))
            {
                return messageElement.GetString() ?? message;
            }
        }
        catch
        {
        }

        return message;
    }
}
