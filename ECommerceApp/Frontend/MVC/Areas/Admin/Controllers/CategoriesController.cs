using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shared;
using Shared.DTOs.Category;
using Frontend.MVC.Services;

namespace MVC.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class CategoriesController : Controller
{
    private readonly IApiClient _apiClient;

    public CategoriesController(IApiClient apiClient)
    {
        _apiClient = apiClient;
    }

    public async Task<IActionResult> Index(CancellationToken cancellationToken = default)
    {
        var response = await _apiClient.GetAsync<ResponseDTO<List<CategoryListItemDto>>>("/api/categories", cancellationToken);
        return View(response?.Data ?? new List<CategoryListItemDto>());
    }

    public IActionResult Create() => View();

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CategoryCreateRequest request, CancellationToken cancellationToken = default)
    {
        await _apiClient.PostAsync<CategoryCreateRequest, ResponseDTO<CategoryResponse>>("/api/categories", request, cancellationToken);
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id, CancellationToken cancellationToken = default)
    {
        var response = await _apiClient.GetAsync<ResponseDTO<CategoryResponse>>($"/api/categories/{id}", cancellationToken);
        return View(response?.Data);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(CategoryUpdateRequest request, CancellationToken cancellationToken = default)
    {
        await _apiClient.PutAsync<CategoryUpdateRequest, ResponseDTO<CategoryResponse>>("/api/categories", request, cancellationToken);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken = default)
    {
        await _apiClient.DeleteAsync($"/api/categories/{id}", cancellationToken);
        return RedirectToAction(nameof(Index));
    }
}
