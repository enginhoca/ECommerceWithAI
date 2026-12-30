using Business.Abstract;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shared.DTOs.Cart;

namespace API.Controllers;

[Authorize]
[Route("api/[controller]")]
public class CartsController : CustomControllerBase
{
    private readonly ICartService _cartService;

    public CartsController(ICartService cartService)
    {
        _cartService = cartService;
    }

    [HttpGet]
    public async Task<IActionResult> Get(CancellationToken cancellationToken)
    {
        var result = await _cartService.GetCartAsync(GetUserId(), cancellationToken);
        return CreateResult(result);
    }

    [HttpPost("items")]
    public async Task<IActionResult> AddItem([FromBody] CartAddItemRequest request, CancellationToken cancellationToken)
    {
        var result = await _cartService.AddItemAsync(GetUserId(), request, cancellationToken);
        return CreateResult(result);
    }

    [HttpPut("items")]
    public async Task<IActionResult> UpdateItem([FromBody] CartUpdateItemRequest request, CancellationToken cancellationToken)
    {
        var result = await _cartService.UpdateItemAsync(GetUserId(), request, cancellationToken);
        return CreateResult(result);
    }

    [HttpDelete("items/{cartItemId:int}")]
    public async Task<IActionResult> RemoveItem(int cartItemId, CancellationToken cancellationToken)
    {
        var result = await _cartService.RemoveItemAsync(GetUserId(), cartItemId, cancellationToken);
        return CreateResult(result);
    }
}