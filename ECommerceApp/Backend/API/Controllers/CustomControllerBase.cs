using Microsoft.AspNetCore.Mvc;
using Shared;
using System.Security.Claims;

namespace API.Controllers;

[ApiController]
public abstract class CustomControllerBase : ControllerBase
{
    protected IActionResult CreateResult<T>(ResponseDTO<T> response)
    {
        return StatusCode(response.StatusCode, response);
    }

    protected string GetUserId()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrWhiteSpace(userId))
        {
            throw new UnauthorizedAccessException("Kullanıcı kimliği bulunamadı.");
        }

        return userId;
    }
}