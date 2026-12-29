using System.ComponentModel.DataAnnotations;

namespace Shared.DTOs.Auth;

public record AuthRegisterRequest(
    [Required, EmailAddress] string Email,
    [Required, MinLength(6)] string Password,
    [Required] string FirstName,
    [Required] string LastName,
    [Required] string Address,
    Gender Gender);
