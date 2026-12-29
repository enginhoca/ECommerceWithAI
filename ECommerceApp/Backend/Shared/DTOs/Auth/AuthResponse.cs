namespace Shared.DTOs.Auth;

public record AuthResponse(string Token, DateTime ExpiresAt, AuthUserDto User);

public record AuthUserDto(string Id, string Email, string FirstName, string LastName);
