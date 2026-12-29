using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using AutoMapper;
using Data.UnitOfWork;
using Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Shared;
using Shared.DTOs.Auth;

using Business.Abstract;

namespace Business.Concrete;

public class AuthService : IAuthService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly JwtConfig _jwtConfig;

    public AuthService(IUnitOfWork unitOfWork, IMapper mapper, IOptions<JwtConfig> jwtConfig)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _jwtConfig = jwtConfig.Value;
    }

    private string GenerateToken(AppUser user, IEnumerable<string> roles)
    {
        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, user.Id),
            new(JwtRegisteredClaimNames.Email, user.Email ?? string.Empty),
            new(ClaimTypes.Name, $"{user.FirstName} {user.LastName}"),
            new(ClaimTypes.NameIdentifier, user.Id)
        };

        foreach (var role in roles)
        {
            claims.Add(new Claim(ClaimTypes.Role, role));
        }

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtConfig.Secret));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var expires = DateTime.UtcNow.AddDays(1);

        var token = new JwtSecurityToken(
            issuer: _jwtConfig.Issuer,
            audience: _jwtConfig.Audience,
            claims: claims,
            expires: expires,
            signingCredentials: creds);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    public async Task<ResponseDTO<AuthResponse>> LoginAsync(AuthLoginRequest request, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request.Email) || string.IsNullOrWhiteSpace(request.Password))
        {
            return ResponseDTO<AuthResponse>.Fail("Email ve şifre zorunludur.", 400);
        }

        var user = await _unitOfWork.Repository<AppUser>()
            .Query()
            .FirstOrDefaultAsync(u => u.NormalizedEmail == request.Email.ToUpperInvariant(), cancellationToken);

        if (user is null)
        {
            return ResponseDTO<AuthResponse>.Fail("Email veya şifre hatalı.", 401);
        }

        var hasher = new PasswordHasher<AppUser>();
        var result = hasher.VerifyHashedPassword(user, user.PasswordHash ?? string.Empty, request.Password);
        if (result == PasswordVerificationResult.Failed)
        {
            return ResponseDTO<AuthResponse>.Fail("Email veya şifre hatalı.", 401);
        }

        var roles = await _unitOfWork.Repository<IdentityUserRole<string>>()
            .Query()
            .Where(ur => ur.UserId == user.Id)
            .Join(_unitOfWork.Repository<IdentityRole>().Query(),
                ur => ur.RoleId,
                r => r.Id,
                (ur, r) => r.Name ?? string.Empty)
            .ToListAsync(cancellationToken);

        var token = GenerateToken(user, roles);
        var response = new AuthResponse(token, DateTime.UtcNow.AddDays(1), _mapper.Map<AuthUserDto>(user));
        return ResponseDTO<AuthResponse>.Success(response, "Giriş başarılı.");
    }

    public async Task<ResponseDTO<AuthResponse>> RegisterAsync(AuthRegisterRequest request, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request.Email) || string.IsNullOrWhiteSpace(request.Password))
        {
            return ResponseDTO<AuthResponse>.Fail("Email ve şifre zorunludur.", 400);
        }

        var exists = await _unitOfWork.Repository<AppUser>()
            .Query()
            .AnyAsync(u => u.NormalizedEmail == request.Email.ToUpperInvariant(), cancellationToken);

        if (exists)
        {
            return ResponseDTO<AuthResponse>.Fail("Bu email zaten kayıtlı.", 409);
        }

        var user = new AppUser
        {
            UserName = request.Email,
            NormalizedUserName = request.Email.ToUpperInvariant(),
            Email = request.Email,
            NormalizedEmail = request.Email.ToUpperInvariant(),
            FirstName = request.FirstName,
            LastName = request.LastName,
            Address = request.Address,
            Gender = request.Gender,
            CreatedDate = DateTime.UtcNow,
            EmailConfirmed = true
        };

        var hasher = new PasswordHasher<AppUser>();
        user.PasswordHash = hasher.HashPassword(user, request.Password);

        await _unitOfWork.Repository<AppUser>().AddAsync(user, cancellationToken);

        var normalRole = await _unitOfWork.Repository<IdentityRole>()
            .Query()
            .FirstOrDefaultAsync(r => r.NormalizedName == "NORMAL", cancellationToken);

        if (normalRole is not null)
        {
            await _unitOfWork.Repository<IdentityUserRole<string>>().AddAsync(
                new IdentityUserRole<string> { UserId = user.Id, RoleId = normalRole.Id }, cancellationToken);
        }

        var cart = new Cart { AppUserId = user.Id, CreatedDate = DateTime.UtcNow };
        await _unitOfWork.Repository<Cart>().AddAsync(cart, cancellationToken);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var roles = normalRole is not null ? new[] { "Normal" } : Array.Empty<string>();
        var token = GenerateToken(user, roles);
        var response = new AuthResponse(token, DateTime.UtcNow.AddDays(1), _mapper.Map<AuthUserDto>(user));
        return ResponseDTO<AuthResponse>.Success(response, "Kayıt başarılı.", 201);
    }
}