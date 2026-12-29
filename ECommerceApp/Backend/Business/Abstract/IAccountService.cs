using Shared;
using Shared.DTOs.Auth;

namespace Business.Abstract;

public interface IAccountService
{
    Task<ResponseDTO<AuthUserDto>> GetProfileAsync(string userId, CancellationToken cancellationToken = default);

    Task<ResponseDTO<AuthUserDto>> UpdateProfileAsync(string userId, UpdateProfileRequest request, CancellationToken cancellationToken = default);
}