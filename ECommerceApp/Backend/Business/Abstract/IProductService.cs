using Microsoft.AspNetCore.Http;
using Shared;
using Shared.DTOs.Product;

namespace Business.Abstract;

public interface IProductService
{
    Task<ResponseDTO<List<ProductListItemDto>>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<ResponseDTO<List<ProductListItemDto>>> GetFilteredAsync(string? search, decimal? minPrice, decimal? maxPrice, int? categoryId, CancellationToken cancellationToken = default);

    Task<ResponseDTO<ProductResponse>> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<ResponseDTO<ProductResponse>> CreateAsync(ProductCreateRequest request, CancellationToken cancellationToken = default);

    Task<ResponseDTO<ProductResponse>> UpdateAsync(ProductUpdateRequest request, CancellationToken cancellationToken = default);

    Task<ResponseDTO<bool>> DeleteAsync(int id, CancellationToken cancellationToken = default);
}