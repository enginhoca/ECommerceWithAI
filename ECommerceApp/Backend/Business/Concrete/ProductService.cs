using AutoMapper;
using Data.UnitOfWork;
using Entities;
using LinqKit;
using Microsoft.EntityFrameworkCore;
using Shared;
using Shared.DTOs.Product;
using Business.Abstract;

namespace Business.Concrete;

public class ProductService : IProductService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly IImageService _imageService;

    public ProductService(IUnitOfWork unitOfWork, IMapper mapper, IImageService imageService)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _imageService = imageService;
    }

    public async Task<ResponseDTO<List<ProductListItemDto>>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var products = await _unitOfWork.Repository<Product>()
            .Query()
            .Include(p => p.ProductCategories).ThenInclude(pc => pc.Category)
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        return ResponseDTO<List<ProductListItemDto>>.Success(_mapper.Map<List<ProductListItemDto>>(products));
    }

    public async Task<ResponseDTO<ProductResponse>> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var product = await _unitOfWork.Repository<Product>()
            .Query()
            .Include(p => p.ProductCategories).ThenInclude(pc => pc.Category)
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
        if (product is null)
        {
            return ResponseDTO<ProductResponse>.Fail("Ürün bulunamadı.", 404);
        }

        return ResponseDTO<ProductResponse>.Success(_mapper.Map<ProductResponse>(product));
    }

    public async Task<ResponseDTO<ProductResponse>> CreateAsync(ProductCreateRequest request, CancellationToken cancellationToken = default)
    {
        var exists = await _unitOfWork.Repository<Product>()
            .Query()
            .AnyAsync(p => p.Name.ToLower() == request.Name.ToLower(), cancellationToken);

        if (exists)
        {
            return ResponseDTO<ProductResponse>.Fail("Aynı adla bir ürün zaten mevcut.", 409);
        }

        var product = _mapper.Map<Product>(request);
        product.CreatedDate = DateTime.UtcNow;

        if (request.Image is not null)
        {
            var uploadResult = await _imageService.UploadAsync(request.Image, cancellationToken);
            if (uploadResult.IsSuccess)
            {
                product.ImageUrl = uploadResult.Data;
            }
        }
        if (request.CategoryIds is not null)
        {
            foreach (var cid in request.CategoryIds)
            {
                product.ProductCategories.Add(new ProductCategory { CategoryId = cid, CreatedDate = DateTime.UtcNow });
            }
        }
        await _unitOfWork.Repository<Product>().AddAsync(product, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var created = await _unitOfWork.Repository<Product>()
            .Query()
            .Include(p => p.ProductCategories).ThenInclude(pc => pc.Category)
            .FirstOrDefaultAsync(p => p.Id == product.Id, cancellationToken);

        return ResponseDTO<ProductResponse>.Success(_mapper.Map<ProductResponse>(created!), "Ürün oluşturuldu.", 201);
    }

    public async Task<ResponseDTO<ProductResponse>> UpdateAsync(ProductUpdateRequest request, CancellationToken cancellationToken = default)
    {
        var product = await _unitOfWork.Repository<Product>()
            .Query()
            .Include(p => p.ProductCategories)
            .FirstOrDefaultAsync(p => p.Id == request.Id, cancellationToken);
        if (product is null)
        {
            return ResponseDTO<ProductResponse>.Fail("Ürün bulunamadı.", 404);
        }

        if (request.Image is not null)
        {
            var uploadResult = await _imageService.UploadAsync(request.Image, cancellationToken);
            if (uploadResult.IsSuccess)
            {
                product.ImageUrl = uploadResult.Data;
            }
        }

        _mapper.Map(request, product);
        product.UpdatedDate = DateTime.UtcNow;
        if (request.CategoryIds is not null)
        {
            // Yalnızca farkı uygula: çıkarılan kategorileri sil, yeni gelenleri ekle, ortak olanlara dokunma.
            var removed = product.ProductCategories
                .Where(pc => !request.CategoryIds.Contains(pc.CategoryId))
                .ToList();
            foreach (var productCategory in removed)
            {
                product.ProductCategories.Remove(productCategory);
            }

            var existingIds = product.ProductCategories.Select(pc => pc.CategoryId).ToHashSet();
            foreach (var cid in request.CategoryIds.Distinct().Where(cid => !existingIds.Contains(cid)).ToList())
            {
                product.ProductCategories.Add(new ProductCategory { ProductId = product.Id, CategoryId = cid, CreatedDate = DateTime.UtcNow });
            }
        }
        _unitOfWork.Repository<Product>().Update(product);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var updated = await _unitOfWork.Repository<Product>()
            .Query()
            .Include(p => p.ProductCategories).ThenInclude(pc => pc.Category)
            .FirstOrDefaultAsync(p => p.Id == product.Id, cancellationToken);

        return ResponseDTO<ProductResponse>.Success(_mapper.Map<ProductResponse>(updated!), "Ürün güncellendi.");
    }

    public async Task<ResponseDTO<bool>> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var product = await _unitOfWork.Repository<Product>()
            .Query()
            .Include(p => p.ProductCategories).ThenInclude(pc => pc.Category)
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
        if (product is null)
        {
            return ResponseDTO<bool>.Fail("Ürün bulunamadı.", 404);
        }

        product.IsDeleted = true;
        product.UpdatedDate = DateTime.UtcNow;
        _unitOfWork.Repository<Product>().Update(product);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return ResponseDTO<bool>.Success(true, "Ürün silindi (soft delete).");
    }

    public async Task<ResponseDTO<List<ProductListItemDto>>> GetFilteredAsync(
        string? search,
        decimal? minPrice,
        decimal? maxPrice,
        int? categoryId,
        CancellationToken cancellationToken = default)
    {
        var predicate = PredicateBuilder.New<Product>(true);

        if (!string.IsNullOrWhiteSpace(search))
        {
            predicate = predicate.And(p => p.Name.Contains(search) || (p.Description != null && p.Description.Contains(search)));
        }

        if (minPrice.HasValue)
        {
            predicate = predicate.And(p => p.Price >= minPrice.Value);
        }

        if (maxPrice.HasValue)
        {
            predicate = predicate.And(p => p.Price <= maxPrice.Value);
        }

        if (categoryId.HasValue)
        {
            predicate = predicate.And(p => p.ProductCategories.Any(pc => pc.CategoryId == categoryId.Value));
        }

        var products = await _unitOfWork.Repository<Product>()
            .Query()
            .AsExpandable()
            .Where(predicate)
            .Include(p => p.ProductCategories).ThenInclude(pc => pc.Category)
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        return ResponseDTO<List<ProductListItemDto>>.Success(_mapper.Map<List<ProductListItemDto>>(products));
    }

    public async Task<ResponseDTO<int>> SoftDeleteByCategoryAsync(int categoryId, CancellationToken cancellationToken = default)
    {
        var products = await _unitOfWork.Repository<Product>()
            .Query()
            .Where(p => p.ProductCategories.Any(pc => pc.CategoryId == categoryId))
            .ToListAsync(cancellationToken);

        foreach (var product in products)
        {
            product.IsDeleted = true;
            product.UpdatedDate = DateTime.UtcNow;
            _unitOfWork.Repository<Product>().Update(product);
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return ResponseDTO<int>.Success(products.Count, "Kategoriye ait ürünler soft-delete yapıldı.");
    }
}