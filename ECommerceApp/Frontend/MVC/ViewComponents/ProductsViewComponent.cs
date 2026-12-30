using Microsoft.AspNetCore.Mvc;
using Shared;
using Shared.DTOs.Product;
using Frontend.MVC.Services;

namespace MVC.ViewComponents;

public class ProductsViewComponent : ViewComponent
{
    private readonly IApiClient _apiClient;

    public ProductsViewComponent(IApiClient apiClient)
    {
        _apiClient = apiClient;
    }

    public async Task<IViewComponentResult> InvokeAsync(CancellationToken cancellationToken = default)
    {
        var response = await _apiClient.GetAsync<ResponseDTO<List<ProductListItemDto>>>("/api/products", cancellationToken);
        return View(response?.Data ?? new List<ProductListItemDto>());
    }
}
