using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shared;
using Shared.DTOs.Category;
using Shared.DTOs.Product;
using Frontend.MVC.Services;

namespace MVC.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class ProductsController : Controller
{
    private readonly IApiClient _apiClient;

    public ProductsController(IApiClient apiClient)
    {
        _apiClient = apiClient;
    }

    public async Task<IActionResult> Index(CancellationToken cancellationToken = default)
    {
        var response = await _apiClient.GetAsync<ResponseDTO<List<ProductListItemDto>>>("/api/products", cancellationToken);
        return View(response?.Data ?? new List<ProductListItemDto>());
    }

    public async Task<IActionResult> Create(CancellationToken cancellationToken = default)
    {
        var categories = await _apiClient.GetAsync<ResponseDTO<List<CategoryListItemDto>>>("/api/categories", cancellationToken);
        ViewBag.Categories = categories?.Data ?? new List<CategoryListItemDto>();
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ProductCreateViewModel model, IFormFile? image, CancellationToken cancellationToken = default)
    {
        var content = new MultipartFormDataContent();
        content.Add(new StringContent(model.Name ?? string.Empty), "name");
        content.Add(new StringContent(model.Description ?? string.Empty), "description");
        content.Add(new StringContent(model.Price.ToString(System.Globalization.CultureInfo.InvariantCulture)), "price");
        content.Add(new StringContent(model.Stock.ToString()), "stock");
        foreach (var id in model.CategoryIds ?? new List<int>())
        {
            content.Add(new StringContent(id.ToString()), "categoryIds");
        }
        if (image is not null)
        {
            content.Add(new StreamContent(image.OpenReadStream()), "Image", image.FileName);
        }

        await _apiClient.PostMultipartAsync<ResponseDTO<ProductResponse>>("/api/products", content, cancellationToken);
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id, CancellationToken cancellationToken = default)
    {
        var product = await _apiClient.GetAsync<ResponseDTO<ProductResponse>>($"/api/products/{id}", cancellationToken);
        var categories = await _apiClient.GetAsync<ResponseDTO<List<CategoryListItemDto>>>("/api/categories", cancellationToken);

        ViewBag.Categories = categories?.Data ?? new List<CategoryListItemDto>();
        return View(product?.Data);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(ProductUpdateViewModel model, IFormFile? image, CancellationToken cancellationToken = default)
    {
        var content = new MultipartFormDataContent();
        content.Add(new StringContent(model.Id.ToString()), "id");
        content.Add(new StringContent(model.Name ?? string.Empty), "name");
        if (model.Description is not null)
        {
            content.Add(new StringContent(model.Description), "description");
        }
        if (model.Price.HasValue)
        {
            content.Add(new StringContent(model.Price.Value.ToString(System.Globalization.CultureInfo.InvariantCulture)), "price");
        }
        if (model.Stock.HasValue)
        {
            content.Add(new StringContent(model.Stock.Value.ToString()), "stock");
        }
        foreach (var id in model.CategoryIds ?? new List<int>())
        {
            content.Add(new StringContent(id.ToString()), "categoryIds");
        }
        if (image is not null)
        {
            content.Add(new StreamContent(image.OpenReadStream()), "Image", image.FileName);
        }

        await _apiClient.PutMultipartAsync<ResponseDTO<ProductResponse>>("/api/products", content, cancellationToken);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken = default)
    {
        await _apiClient.DeleteAsync($"/api/products/{id}", cancellationToken);
        return RedirectToAction(nameof(Index));
    }
}

public class ProductCreateViewModel
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public decimal Price { get; set; }
    public int Stock { get; set; }
    public List<int> CategoryIds { get; set; } = new();
}

public class ProductUpdateViewModel
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public decimal? Price { get; set; }
    public int? Stock { get; set; }
    public List<int> CategoryIds { get; set; } = new();
}
