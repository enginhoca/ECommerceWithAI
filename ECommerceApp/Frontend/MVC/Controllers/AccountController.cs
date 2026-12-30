using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shared;
using Shared.DTOs.Auth;
using Frontend.MVC.Services;

namespace MVC.Controllers;

[Authorize]
public class AccountController : Controller
{
    private readonly IApiClient _apiClient;

    public AccountController(IApiClient apiClient)
    {
        _apiClient = apiClient;
    }

    [HttpGet]
    public async Task<IActionResult> Profile(CancellationToken cancellationToken = default)
    {
        var response = await _apiClient.GetAsync<ResponseDTO<AuthUserDto>>("/api/account/profile", cancellationToken);

        if (response is null || !response.IsSuccess || response.Data is null)
        {
            return Challenge();
        }

        return View(response.Data);
    }
}
