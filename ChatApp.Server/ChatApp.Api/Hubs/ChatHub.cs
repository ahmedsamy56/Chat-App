using ChatApp.Api.Hubs.HubsDto;
using ChatApp.Domain.Entities;
using ChatApp.Domain.Interfaces.IServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.SignalR;
using System.Collections.Concurrent;

namespace ChatApp.Api.Hubs
{
    [Authorize]
    public class ChatHub : Hub
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly IMessageService _messageService;
        private readonly ICurrentUserService _currentUserService;

        public static readonly ConcurrentDictionary<string, string> OnlineUsers = new(); // userId -> connectionId

        public ChatHub(
            UserManager<AppUser> userManager,
            IMessageService messageService,
            ICurrentUserService currentUserService)
        {
            _userManager = userManager;
            _messageService = messageService;
            _currentUserService = currentUserService;
        }

        public override async Task OnConnectedAsync()
        {
            var userId = _currentUserService.GetUserId();

            if (string.IsNullOrEmpty(userId))
                throw new ArgumentNullException(nameof(userId), "User ID cannot be null or empty.");

            var currentUser = await _userManager.FindByIdAsync(userId);
            var connectionId = Context.ConnectionId;

            // Add user to online users
            OnlineUsers.AddOrUpdate(userId, connectionId, (key, oldValue) => connectionId);

            await Clients.All.SendAsync("UserStatusUpdate", userId, true);


        }

        public async Task LoadMessages(string receiverId)
        {
            var currentUserId = _currentUserService.GetUserId();
            if (string.IsNullOrEmpty(currentUserId))
                return;

            var messages = await _messageService.GetConversationAsync(currentUserId, receiverId);

            if (OnlineUsers.TryGetValue(currentUserId, out var connectionId))
            {
                await Clients.Client(connectionId).SendAsync("ReceiveMessageList", messages);
            }

            var changed = await _messageService.MarkAsReadAsync(currentUserId, receiverId);
            if (changed > 0)
            {
                if (OnlineUsers.TryGetValue(currentUserId, out var callerConnectionId))
                {
                    await Clients.Client(callerConnectionId).SendAsync("UnreadReset", receiverId);
                }
                if (OnlineUsers.TryGetValue(receiverId, out var receiverConnectionId))
                {
                    await Clients.Client(receiverConnectionId).SendAsync("ConversationRead", currentUserId);
                }
            }
        }

        public async Task MarkConversationRead(string otherUserId)
        {
            var currentUserId = _currentUserService.GetUserId();
            if (string.IsNullOrEmpty(currentUserId))
                return;

            var changed = await _messageService.MarkAsReadAsync(currentUserId, otherUserId);
            if (changed > 0)
            {
                if (OnlineUsers.TryGetValue(otherUserId, out var otherConnectionId))
                {
                    await Clients.Client(otherConnectionId).SendAsync("ConversationRead", currentUserId);
                }
            }
        }

        public async Task SendMessage(MessageRequestDto messageRequestDto)
        {
            var senderId = _currentUserService.GetUserId();
            var receiverId = messageRequestDto.ReceiverId;

            if (string.IsNullOrEmpty(senderId))
                throw new ArgumentNullException(nameof(senderId), "Sender ID cannot be null.");

            var message = await _messageService.SendMessageAsync(senderId, receiverId, messageRequestDto.Content);

            var response = new MessageResponseDto
            {
                Id = message.Id,
                SenderId = message.SenderId,
                ReceiverId = message.ReceiverId,
                Content = message.Content,
                CreatedAt = message.CreatedDate,
                IsRead = message.IsRead
            };

            if (OnlineUsers.TryGetValue(receiverId, out var receiverConnectionId))
            {
                await Clients.Client(receiverConnectionId).SendAsync("ReceiveMessage", response);

                await Clients.Client(receiverConnectionId).SendAsync("UnreadDelta", senderId, 1);
            }

            if (OnlineUsers.TryGetValue(senderId, out var senderConnectionId))
            {
                await Clients.Client(senderConnectionId).SendAsync("ReceiveMessage", response);
            }
        }


        public override async Task OnDisconnectedAsync(Exception? exception)
        {
            var userId = _currentUserService.GetUserId();
            if (!string.IsNullOrEmpty(userId))
            {
                OnlineUsers.TryRemove(userId, out _);
                // Notify all clients that this user is now offline
                await Clients.All.SendAsync("UserStatusUpdate", userId, false);
            }
        }

        public async Task GetUserDetails(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
            {
                await Clients.Caller.SendAsync("UserNotFound");
                return;
            }

            var response = new OnlineUserDto
            {
                UserName = user.UserName,
                FullName = user.FullName,
                ProfileImage = user.ProfileImage,
                Email = user.Email,
                IsOnline = OnlineUsers.ContainsKey(user.Id),
                UnreadMessagesCount = 0
            };

            await Clients.Caller.SendAsync("ReceiveUserDetails", response);
        }

        public async Task CheckUserStatus(string userId)
        {
            var isOnline = OnlineUsers.ContainsKey(userId);
            await Clients.Caller.SendAsync("UserStatusUpdate", userId, isOnline);
        }
    }


}
