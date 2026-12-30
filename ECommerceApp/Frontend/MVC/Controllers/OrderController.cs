using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shared;
using Shared.DTOs.Order;
using Frontend.MVC.Services;

namespace MVC.Controllers;

[Authorize]
public class OrderController : Controller
{
    private readonly IApiClient _apiClient;

    public OrderController(IApiClient apiClient)
    {
        _apiClient = apiClient;
    }

    public async Task<IActionResult> Index(CancellationToken cancellationToken = default)
    {
        var orders = await _apiClient.GetAsync<ResponseDTO<List<OrderListItemDto>>>("/api/orders/me", cancellationToken);
        return View(orders?.Data ?? new List<OrderListItemDto>());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Checkout(CancellationToken cancellationToken = default)
    {
        try
        {
            await _apiClient.PostAsync<object, ResponseDTO<OrderResponse>>("/api/orders/checkout", new { }, cancellationToken);
            TempData["Success"] = "Sipariş oluşturuldu.";
            return RedirectToAction(nameof(Index));
        }
        catch (HttpRequestException ex)
        {
            var message = "Sipariş oluşturulamadı.";
            try
            {
                using var document = System.Text.Json.JsonDocument.Parse(ex.Message);
                if (document.RootElement.TryGetProperty("message", out var messageElement))
                {
                    message = messageElement.GetString() ?? message;
                }
            }
            catch
            {
                if (!string.IsNullOrWhiteSpace(ex.Message))
                {
                    message = ex.Message;
                }
            }

            TempData["Error"] = message;
            return RedirectToAction("Index", "Cart");
        }
    }
}
