using Microsoft.AspNetCore.Mvc;
using Shared;
using Shared.DTOs.Category;
using Shared.DTOs.Product;
using Frontend.MVC.Services;

namespace MVC.Controllers;

public class HomeController : Controller
{
    private readonly IApiClient _apiClient;

    public HomeController(IApiClient apiClient)
    {
        _apiClient = apiClient;
    }

    public async Task<IActionResult> Index(int? categoryId, CancellationToken cancellationToken = default)
    {
        var endpoint = categoryId.HasValue
            ? $"/api/products/filter?categoryId={categoryId.Value}"
            : "/api/products";
        var products = await _apiClient.GetAsync<ResponseDTO<List<ProductListItemDto>>>(endpoint, cancellationToken);
        var categories = await _apiClient.GetAsync<ResponseDTO<List<CategoryListItemDto>>>("/api/categories", cancellationToken);

        ViewBag.Products = products?.Data ?? new List<ProductListItemDto>();
        ViewBag.Categories = categories?.Data ?? new List<CategoryListItemDto>();
        ViewBag.CurrentCategoryId = categoryId;

        return View();
    }

    public async Task<IActionResult> Detail(int id, CancellationToken cancellationToken = default)
    {
        var response = await _apiClient.GetAsync<ResponseDTO<ProductResponse>>($"/api/products/{id}", cancellationToken);
        if (response is null || !response.IsSuccess || response.Data is null)
        {
            return NotFound();
        }

        return View(response.Data);
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new Models.ErrorViewModel { RequestId = HttpContext.TraceIdentifier });
    }
}
