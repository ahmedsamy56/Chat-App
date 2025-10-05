using ChatApp.Domain.Entities;

namespace ChatApp.Domain.Interfaces.IServices
{
    public interface ICurrentUserService
    {
        string? GetUserId();
        string? GetUserEmail();
        Task<AppUser?> GetCurrentUserAsync();
    }

}
