using AutoMapper;
using Entities;
using Shared.DTOs.Auth;

namespace Business.Mappings;

public class AuthProfile : Profile
{
    public AuthProfile()
    {
        CreateMap<AppUser, AuthUserDto>();
    }
}