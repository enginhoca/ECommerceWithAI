using AutoMapper;
using Data.UnitOfWork;
using Entities;
using Microsoft.EntityFrameworkCore;
using Shared;
using Shared.DTOs.Auth;

using Business.Abstract;

namespace Business.Concrete;

public class AccountService : IAccountService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public AccountService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<ResponseDTO<AuthUserDto>> GetProfileAsync(string userId, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(userId))
        {
            return ResponseDTO<AuthUserDto>.Fail("Kullanıcı bulunamadı.", 400);
        }

        var user = await _unitOfWork.Repository<AppUser>().GetByIdAsync(userId, cancellationToken);
        if (user is null)
        {
            return ResponseDTO<AuthUserDto>.Fail("Kullanıcı bulunamadı.", 404);
        }

        return ResponseDTO<AuthUserDto>.Success(_mapper.Map<AuthUserDto>(user));
    }

    public async Task<ResponseDTO<AuthUserDto>> UpdateProfileAsync(string userId, UpdateProfileRequest request, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(userId))
        {
            return ResponseDTO<AuthUserDto>.Fail("Kullanıcı bulunamadı.", 400);
        }

        if (string.IsNullOrWhiteSpace(request.FirstName) || string.IsNullOrWhiteSpace(request.LastName) || string.IsNullOrWhiteSpace(request.Address))
        {
            return ResponseDTO<AuthUserDto>.Fail("Ad, soyad ve adres zorunludur.", 400);
        }

        var user = await _unitOfWork.Repository<AppUser>().GetByIdAsync(userId, cancellationToken);
        if (user is null)
        {
            return ResponseDTO<AuthUserDto>.Fail("Kullanıcı bulunamadı.", 404);
        }

        user.FirstName = request.FirstName;
        user.LastName = request.LastName;
        user.Address = request.Address;
        user.UpdatedDate = DateTime.UtcNow;

        _unitOfWork.Repository<AppUser>().Update(user);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return ResponseDTO<AuthUserDto>.Success(_mapper.Map<AuthUserDto>(user), "Profil güncellendi.");
    }
}