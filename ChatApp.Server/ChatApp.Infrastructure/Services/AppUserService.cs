using ChatApp.Domain.Entities;
using ChatApp.Domain.Helpers;
using ChatApp.Domain.Helpers.Auth;
using ChatApp.Domain.Interfaces.IRepositories;
using ChatApp.Domain.Interfaces.IServices;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;

namespace ChatApp.Infrastructure.Services
{
    public class AppUserService : IAppUserService
    {

        #region Fields
        private readonly UserManager<AppUser> _userManager;
        private readonly IFileService _fileService;
        private readonly ICurrentUserService _currentUserService;
        private readonly IFriendRepository _friendRepository;
        private readonly IMessageRepository _messageRepository;
        #endregion

        #region Constructors
        public AppUserService(UserManager<AppUser> userManager, IFileService fileService, ICurrentUserService currentUserService, IFriendRepository friendRepository, IMessageRepository messageRepository)
        {
            _userManager = userManager;
            _fileService = fileService;
            _currentUserService = currentUserService;
            _friendRepository = friendRepository;
            _messageRepository = messageRepository;
        }
        #endregion

        #region Functions
        public async Task<string> AddUserAsync(AppUser user, string password, IFormFile file)
        {
            try
            {
                //Upload Or Default Image
                var profileImage = await _fileService.UploadImageAsync("Users", file);
                switch (profileImage)
                {
                    case "NoImage":
                    case "FailedToUploadImage":
                        profileImage = "/Users/DefaultProfile.jpeg";
                        break;
                }
                user.ProfileImage = profileImage;

                var existUser = await _userManager.FindByEmailAsync(user.Email);
                if (existUser != null) return "EmailIsExist";
                //Create
                var createResult = await _userManager.CreateAsync(user, password);
                if (!createResult.Succeeded)
                    return string.Join(",", createResult.Errors.Select(x => x.Description).ToList());
                //Assign Role
                await _userManager.AddToRoleAsync(user, SD.UserRole);

                return "Success";
            }
            catch (Exception ex)
            {
                return "Failed";
            }
        }

        public async Task<string> ChangePasswordAsync(string currentPassword, string newPassword)
        {
            var currentUserId = _currentUserService.GetUserId();
            if (string.IsNullOrEmpty(currentUserId))
                return "User not found.";

            var user = await _userManager.FindByIdAsync(currentUserId);
            if (user == null)
                return "User not found.";

            var result = await _userManager.ChangePasswordAsync(user, currentPassword, newPassword);
            return result.Succeeded ? "Success" : string.Join(",", result.Errors.Select(x => x.Description));
        }

        public async Task<string> UpdateProfileImageAsync(IFormFile imageFile)
        {
            var currentUserId = _currentUserService.GetUserId();
            if (string.IsNullOrEmpty(currentUserId))
                return "User not found";

            var user = await _userManager.FindByIdAsync(currentUserId);
            if (user == null)
                return "User not found";

            // Delete old image if exists and not default
            if (!string.IsNullOrEmpty(user.ProfileImage) && user.ProfileImage != "/Users/DefaultProfile.jpeg")
            {
                var deleteResult = _fileService.DeleteImage(user.ProfileImage);
                if (deleteResult == "FailedToDeleteImage")
                {
                    return "Failed to delete old image";
                }
            }
            // Upload new image
            var profileImage = await _fileService.UploadImageAsync("Users", imageFile);
            if (profileImage == "FailedToUploadImage")
                return "Failed to upload image";

            user.ProfileImage = profileImage;
            var result = await _userManager.UpdateAsync(user);
            return result.Succeeded ? profileImage : string.Join(",", result.Errors.Select(x => x.Description));
        }

        public async Task<string> UpdateProfileAsync(string fullName, string phoneNumber)
        {
            var currentUserId = _currentUserService.GetUserId();
            if (string.IsNullOrEmpty(currentUserId))
                return "User not found";

            var user = await _userManager.FindByIdAsync(currentUserId);
            if (user == null)
                return "User not found";

            user.FullName = fullName;
            user.PhoneNumber = phoneNumber;

            var result = await _userManager.UpdateAsync(user);
            return result.Succeeded ? "Success" : string.Join(",", result.Errors.Select(x => x.Description));
        }

        public async Task<List<UserInfo>> GetUsersForChatAsync()
        {
            var currentUserId = _currentUserService.GetUserId();
            var usersQuery = _userManager.Users.Where(u => u.Id != currentUserId);

            var friends = _friendRepository.QueryByUser(currentUserId);

            var friendPairs = friends
                .Select(f => new
                {
                    OtherUserId = f.UserId1 == currentUserId ? f.UserId2 : f.UserId1,
                    f.LastMessageDate
                });

            var friendUsers = usersQuery
                .Join(friendPairs,
                    u => u.Id,
                    f => f.OtherUserId,
                    (u, f) => new { u, f.LastMessageDate });

            var orderedUsers = friendUsers
                .GroupBy(x => new { x.u.Id, x.u.FullName, x.u.Email, x.u.PhoneNumber, x.u.ProfileImage })
                .Select(g => new
                {
                    User = g.Key,
                    Last = g.Max(x => x.LastMessageDate)
                })
                .OrderByDescending(x => x.Last)
                .ThenBy(x => x.User.FullName)
                .Select(x => new UserInfo
                {
                    Id = x.User.Id,
                    FullName = x.User.FullName,
                    Email = x.User.Email,
                    PhoneNumber = x.User.PhoneNumber,
                    ProfileImage = x.User.ProfileImage
                })
                .ToList();

            var unreadCounts = _messageRepository
                .GetUnreadCountsForReceiver(currentUserId)
                .ToList()
                .ToDictionary(k => k.SenderId, v => v.Count);

            foreach (var u in orderedUsers)
            {
                if (unreadCounts.TryGetValue(u.Id, out var cnt))
                {
                    u.UnreadMessagesCount = cnt;
                }
            }

            return await Task.FromResult(orderedUsers);
        }

        public async Task<List<UserInfo>> SearchNewUsersAsync(string term)
        {
            var currentUserId = _currentUserService.GetUserId();
            term = term?.Trim() ?? string.Empty;

            var friendUserIds = _friendRepository.QueryByUser(currentUserId)
                .Select(f => f.UserId1 == currentUserId ? f.UserId2 : f.UserId1);

            var users = _userManager.Users
                .Where(u => u.Id != currentUserId && !friendUserIds.Contains(u.Id) &&
                            (
                                (!string.IsNullOrEmpty(u.Email) && u.Email.Contains(term)) ||
                                (!string.IsNullOrEmpty(u.PhoneNumber) && u.PhoneNumber.Contains(term))
                            ))
                .Select(u => new UserInfo
                {
                    Id = u.Id,
                    FullName = u.FullName,
                    Email = u.Email,
                    PhoneNumber = u.PhoneNumber,
                    ProfileImage = u.ProfileImage
                })
                .ToList();

            return await Task.FromResult(users);
        }

        public async Task<List<UserInfo>> SearchUsersAsync(string term)
        {
            var currentUserId = _currentUserService.GetUserId();
            term = term?.Trim() ?? string.Empty;
            var users = _userManager.Users
                .Where(u => u.Id != currentUserId &&
                            (
                                (!string.IsNullOrEmpty(u.Email) && u.Email.Contains(term)) ||
                                (!string.IsNullOrEmpty(u.PhoneNumber) && u.PhoneNumber.Contains(term))
                            ))
                .Select(u => new UserInfo
                {
                    Id = u.Id,
                    FullName = u.FullName,
                    Email = u.Email,
                    PhoneNumber = u.PhoneNumber,
                    ProfileImage = u.ProfileImage
                })
                .ToList();

            return await Task.FromResult(users);
        }


        #endregion



    }
}
