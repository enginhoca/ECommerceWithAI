using Business.Abstract;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shared.DTOs.Product;

namespace API.Controllers;

[Route("api/[controller]")]
public class ProductsController : CustomControllerBase
{
    private readonly IProductService _productService;

    public ProductsController(IProductService productService)
    {
        _productService = productService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        return CreateResult(await _productService.GetAllAsync(cancellationToken));
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
    {
        return CreateResult(await _productService.GetByIdAsync(id, cancellationToken));
    }

    [HttpGet("filter")]
    public async Task<IActionResult> GetFiltered(
        [FromQuery] string? search,
        [FromQuery] decimal? minPrice,
        [FromQuery] decimal? maxPrice,
        [FromQuery] int? categoryId,
        CancellationToken cancellationToken)
    {
        return CreateResult(await _productService.GetFilteredAsync(search, minPrice, maxPrice, categoryId, cancellationToken));
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    [Consumes("multipart/form-data")]
    public async Task<IActionResult> Create([FromForm] ProductCreateRequest request, CancellationToken cancellationToken)
    {
        return CreateResult(await _productService.CreateAsync(request, cancellationToken));
    }

    [Authorize(Roles = "Admin")]
    [HttpPut]
    [Consumes("multipart/form-data")]
    public async Task<IActionResult> Update([FromForm] ProductUpdateRequest request, CancellationToken cancellationToken)
    {
        return CreateResult(await _productService.UpdateAsync(request, cancellationToken));
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        return CreateResult(await _productService.DeleteAsync(id, cancellationToken));
    }
}