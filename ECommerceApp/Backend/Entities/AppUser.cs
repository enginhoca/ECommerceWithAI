using Microsoft.AspNetCore.Identity;
using Shared;

namespace Entities;

public class AppUser : IdentityUser
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public Gender Gender { get; set; }
    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedDate { get; set; }
    public bool IsDeleted { get; set; }
    public Cart Cart { get; set; } = null!;
    public ICollection<Order> Orders { get; set; } = new List<Order>();
}
