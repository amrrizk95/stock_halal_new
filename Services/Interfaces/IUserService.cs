using HalalStocks.Models;

namespace HalalStocks.Services.Interfaces;

public interface IUserService
{
    Task<IEnumerable<AppUser>> GetAllAsync();
    Task<IEnumerable<AppUser>> GetAdminUsersAsync();
    Task<IEnumerable<AppUser>> GetPublicUsersAsync();
    Task<AppUser?> GetByIdAsync(string id);
    Task<(bool Success, IEnumerable<string> Errors)> CreateAsync(AppUser user, string password);
    Task<(bool Success, IEnumerable<string> Errors)> UpdateRoleAsync(string id, UserRole role);
    Task<(bool Success, string Error)> DeleteAsync(string id, string currentUserId);
    Task<(bool Success, IEnumerable<string> Errors)> UpdateUserAsync(string id, string? fullName, string? firstName, string? lastName, string email, string? phoneNumber, bool? interestedInPaid, UserRole? role);
    Task<(bool Success, IEnumerable<string> Errors)> ResetPasswordAsync(string id, string newPassword);
    Task<int> GetCountAsync();
}
