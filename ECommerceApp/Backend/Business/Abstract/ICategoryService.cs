using Shared;
using Shared.DTOs.Category;

namespace Business.Abstract;

public interface ICategoryService
{
    Task<ResponseDTO<List<CategoryListItemDto>>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<ResponseDTO<CategoryResponse>> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<ResponseDTO<CategoryResponse>> CreateAsync(CategoryCreateRequest request, CancellationToken cancellationToken = default);

    Task<ResponseDTO<CategoryResponse>> UpdateAsync(CategoryUpdateRequest request, CancellationToken cancellationToken = default);

    Task<ResponseDTO<bool>> DeleteAsync(int id, CancellationToken cancellationToken = default);
}