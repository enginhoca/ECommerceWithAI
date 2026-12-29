namespace Shared.DTOs.Auth;

public record AuthRegisterRequest(string Email, string Password, string FirstName, string LastName, string Address, Gender Gender);
