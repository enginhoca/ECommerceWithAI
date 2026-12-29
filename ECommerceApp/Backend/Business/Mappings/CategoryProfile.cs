using AutoMapper;
using Entities;
using Shared.DTOs.Category;

namespace Business.Mappings;

public class CategoryProfile : Profile
{
    public CategoryProfile()
    {
        CreateMap<Category, CategoryResponse>();
        CreateMap<Category, CategoryListItemDto>();
        CreateMap<CategoryCreateRequest, Category>();
        CreateMap<CategoryUpdateRequest, Category>();
    }
}