using ChatApp.Domain.Entities;
using ChatApp.Domain.Helpers.Auth;
using Microsoft.AspNetCore.Http;

namespace ChatApp.Domain.Interfaces.IServices
{
    public interface IAppUserService
    {
        public Task<string> AddUserAsync(AppUser user, string password, IFormFile file);
        public Task<List<UserInfo>> GetUsersForChatAsync();
        public Task<List<UserInfo>> SearchUsersAsync(string term);
        public Task<List<UserInfo>> SearchNewUsersAsync(string term);
        public Task<string> UpdateProfileAsync(string fullName, string phoneNumber);
        public Task<string> UpdateProfileImageAsync(IFormFile imageFile);
        public Task<string> ChangePasswordAsync(string currentPassword, string newPassword);
    }
}
