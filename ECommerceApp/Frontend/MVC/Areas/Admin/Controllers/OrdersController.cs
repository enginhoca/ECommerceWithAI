using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shared;
using Shared.DTOs.Order;
using Frontend.MVC.Services;

namespace MVC.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class OrdersController : Controller
{
    private readonly IApiClient _apiClient;

    public OrdersController(IApiClient apiClient)
    {
        _apiClient = apiClient;
    }

    public async Task<IActionResult> Index(CancellationToken cancellationToken = default)
    {
        var response = await _apiClient.GetAsync<ResponseDTO<List<OrderListItemDto>>>("/api/orders/all", cancellationToken);
        return View(response?.Data ?? new List<OrderListItemDto>());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateStatus(int id, int status, CancellationToken cancellationToken = default)
    {
        await _apiClient.PutAsync<OrderUpdateStatusRequest, ResponseDTO<OrderResponse>>(
            $"/api/orders/{id}/status", new OrderUpdateStatusRequest(id, (Shared.OrderStatus)status), cancellationToken);

        return RedirectToAction(nameof(Index));
    }
}
