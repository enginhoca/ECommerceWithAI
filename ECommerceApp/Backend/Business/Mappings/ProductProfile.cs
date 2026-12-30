using AutoMapper;
using Entities;
using Shared.DTOs.Category;
using Shared.DTOs.Product;

namespace Business.Mappings;

public class ProductProfile : Profile
{
    public ProductProfile()
    {
        CreateMap<Product, ProductResponse>()
            .ConstructUsing(src => new ProductResponse(
                src.Id,
                src.Name,
                src.Description,
                src.Price,
                src.Stock,
                src.ImageUrl,
                src.ProductCategories
                    .Where(pc => pc.Category != null)
                    .Select(pc => new CategoryListItemDto(pc.Category.Id, pc.Category.Name, pc.Category.Description))
                    .ToList(),
                src.CreatedDate,
                src.IsDeleted));
        CreateMap<Product, ProductListItemDto>()
            .ConstructUsing(src => new ProductListItemDto(
                src.Id,
                src.Name,
                src.Price,
                src.Stock,
                src.ImageUrl,
                src.ProductCategories
                    .Where(pc => pc.Category != null)
                    .Select(pc => new CategoryListItemDto(pc.Category.Id, pc.Category.Name, pc.Category.Description))
                    .ToList()));

        CreateMap<ProductCreateRequest, Product>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedDate, opt => opt.Ignore())
            .ForMember(dest => dest.UpdatedDate, opt => opt.Ignore())
            .ForMember(dest => dest.IsDeleted, opt => opt.Ignore());

        CreateMap<ProductUpdateRequest, Product>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedDate, opt => opt.Ignore())
            .ForMember(dest => dest.UpdatedDate, opt => opt.Ignore())
            .ForMember(dest => dest.IsDeleted, opt => opt.Ignore())
            .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));
    }
}