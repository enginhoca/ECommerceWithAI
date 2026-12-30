using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shared;
using Shared.DTOs.Order;
using Shared.DTOs.Product;
using Frontend.MVC.Services;

namespace MVC.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class HomeController : Controller
{
    private readonly IApiClient _apiClient;

    public HomeController(IApiClient apiClient)
    {
        _apiClient = apiClient;
    }

    public async Task<IActionResult> Index(CancellationToken cancellationToken = default)
    {
        var products = await _apiClient.GetAsync<ResponseDTO<List<ProductListItemDto>>>("/api/products", cancellationToken);
        var orders = await _apiClient.GetAsync<ResponseDTO<List<OrderListItemDto>>>("/api/orders/all", cancellationToken);

        ViewBag.ProductCount = products?.Data?.Count ?? 0;
        ViewBag.OrderCount = orders?.Data?.Count ?? 0;

        return View();
    }
}
