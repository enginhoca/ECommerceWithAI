using System.ComponentModel.DataAnnotations;

namespace Shared.DTOs.Auth;

public record UpdateProfileRequest(
    [Required] string FirstName,
    [Required] string LastName,
    [Required] string Address);
