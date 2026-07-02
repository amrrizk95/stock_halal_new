using Microsoft.AspNetCore.Identity;

namespace HalalStocks.Models;

public enum UserRole { SuperAdmin, Admin, Editor, User }

public class AppUser : IdentityUser
{
    public string FullName { get; set; } = string.Empty;
    public UserRole Role { get; set; } = UserRole.Editor;

    // Public user fields
    public string? FirstName { get; set; }
    public string? LastName  { get; set; }
    public bool InterestedInPaidVersion { get; set; } = false;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
