using Microsoft.AspNetCore.Mvc;
using Shared;
using Shared.DTOs.Category;
using Frontend.MVC.Services;

namespace MVC.ViewComponents;

public class CategoriesMenuViewComponent : ViewComponent
{
    private readonly IApiClient _apiClient;

    public CategoriesMenuViewComponent(IApiClient apiClient)
    {
        _apiClient = apiClient;
    }

    public async Task<IViewComponentResult> InvokeAsync(CancellationToken cancellationToken = default)
    {
        var response = await _apiClient.GetAsync<ResponseDTO<List<CategoryListItemDto>>>("/api/categories", cancellationToken);
        return View(response?.Data ?? new List<CategoryListItemDto>());
    }
}
