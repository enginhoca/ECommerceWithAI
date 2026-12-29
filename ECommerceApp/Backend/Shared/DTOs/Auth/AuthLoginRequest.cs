using System.ComponentModel.DataAnnotations;

namespace Shared.DTOs.Auth;

public record AuthLoginRequest(
    [Required, EmailAddress] string Email,
    [Required, MinLength(6)] string Password);
