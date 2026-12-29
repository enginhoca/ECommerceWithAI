using AutoMapper;
using Data.UnitOfWork;
using Entities;
using Microsoft.EntityFrameworkCore;
using Shared;
using Shared.DTOs.Category;

using Business.Abstract;

namespace Business.Concrete;

public class CategoryService : ICategoryService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public CategoryService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<ResponseDTO<List<CategoryListItemDto>>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var categories = await _unitOfWork.Repository<Category>()
            .Query()
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        return ResponseDTO<List<CategoryListItemDto>>.Success(_mapper.Map<List<CategoryListItemDto>>(categories));
    }

    public async Task<ResponseDTO<CategoryResponse>> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var category = await _unitOfWork.Repository<Category>().GetByIdAsync(id, cancellationToken);
        if (category is null)
        {
            return ResponseDTO<CategoryResponse>.Fail("Kategori bulunamadı.", 404);
        }

        return ResponseDTO<CategoryResponse>.Success(_mapper.Map<CategoryResponse>(category));
    }

    public async Task<ResponseDTO<CategoryResponse>> CreateAsync(CategoryCreateRequest request, CancellationToken cancellationToken = default)
    {
        var category = _mapper.Map<Category>(request);
        category.CreatedDate = DateTime.UtcNow;
        await _unitOfWork.Repository<Category>().AddAsync(category, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return ResponseDTO<CategoryResponse>.Success(_mapper.Map<CategoryResponse>(category), "Kategori oluşturuldu.", 201);
    }

    public async Task<ResponseDTO<CategoryResponse>> UpdateAsync(CategoryUpdateRequest request, CancellationToken cancellationToken = default)
    {
        var category = await _unitOfWork.Repository<Category>().GetByIdAsync(request.Id, cancellationToken);
        if (category is null)
        {
            return ResponseDTO<CategoryResponse>.Fail("Kategori bulunamadı.", 404);
        }

        _mapper.Map(request, category);
        category.UpdatedDate = DateTime.UtcNow;
        _unitOfWork.Repository<Category>().Update(category);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return ResponseDTO<CategoryResponse>.Success(_mapper.Map<CategoryResponse>(category), "Kategori güncellendi.");
    }

    public async Task<ResponseDTO<bool>> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var category = await _unitOfWork.Repository<Category>().GetByIdAsync(id, cancellationToken);
        if (category is null)
        {
            return ResponseDTO<bool>.Fail("Kategori bulunamadı.", 404);
        }

        category.IsDeleted = true;
        category.UpdatedDate = DateTime.UtcNow;
        _unitOfWork.Repository<Category>().Update(category);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return ResponseDTO<bool>.Success(true, "Kategori silindi (soft delete).");
    }
}