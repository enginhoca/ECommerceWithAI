using Shared;
using Shared.DTOs.Auth;

namespace Business.Abstract;

public interface IAuthService
{
    Task<ResponseDTO<AuthResponse>> LoginAsync(AuthLoginRequest request, CancellationToken cancellationToken = default);

    Task<ResponseDTO<AuthResponse>> RegisterAsync(AuthRegisterRequest request, CancellationToken cancellationToken = default);
}