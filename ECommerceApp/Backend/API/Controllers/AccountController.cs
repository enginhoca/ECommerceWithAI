using Business.Abstract;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shared.DTOs.Auth;

namespace API.Controllers;

[Authorize]
[Route("api/[controller]")]
public class AccountController : CustomControllerBase
{
    private readonly IAccountService _accountService;

    public AccountController(IAccountService accountService)
    {
        _accountService = accountService;
    }

    [HttpGet("profile")]
    public async Task<IActionResult> GetProfile(CancellationToken cancellationToken)
    {
        var result = await _accountService.GetProfileAsync(GetUserId(), cancellationToken);
        return CreateResult(result);
    }

    [HttpPut("profile")]
    public async Task<IActionResult> UpdateProfile([FromBody] UpdateProfileRequest request, CancellationToken cancellationToken)
    {
        var result = await _accountService.UpdateProfileAsync(GetUserId(), request, cancellationToken);
        return CreateResult(result);
    }
}