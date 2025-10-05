using ChatApp.Domain.Entities;
using ChatApp.Domain.Interfaces.IRepositories;
using ChatApp.Domain.Interfaces.IServices;
using Microsoft.EntityFrameworkCore;

namespace ChatApp.Infrastructure.Services
{
    public class MessageService : IMessageService
    {

        #region Fields
        private readonly IMessageRepository _messageRepository;
        private readonly IFriendRepository _friendRepository;

        #endregion

        #region Constructors
        public MessageService(IMessageRepository messageRepository, IFriendRepository friendRepository)
        {
            _messageRepository = messageRepository;
            _friendRepository = friendRepository;
        }
        #endregion

        #region Functions      
        public async Task<Message> SendMessageAsync(string senderId, string receiverId, string content)
        {
            var message = new Message
            {
                SenderId = senderId,
                ReceiverId = receiverId,
                Content = content,
                CreatedDate = DateTime.UtcNow,
                IsRead = false
            };

            var saved = await _messageRepository.AddAsync(message);

            var (first, second) = NormalizePair(senderId, receiverId);
            var friend = await _friendRepository.GetByUsersAsync(first, second);
            if (friend == null)
            {
                friend = new Friend
                {
                    UserId1 = first,
                    UserId2 = second,
                    LastMessageDate = saved.CreatedDate
                };
                await _friendRepository.AddAsync(friend);
            }
            else
            {
                friend = new Friend
                {
                    Id = friend.Id,
                    UserId1 = friend.UserId1,
                    UserId2 = friend.UserId2,
                    LastMessageDate = saved.CreatedDate
                };
                await _friendRepository.UpdateAsync(friend);
            }

            return saved;
        }

        public async Task<List<Message>> GetConversationAsync(string currentUserId, string otherUserId)
        {
            var query = _messageRepository.GetConversationQueryable(currentUserId, otherUserId);

            return await query.ToListAsync();
        }

        public async Task<int> MarkAsReadAsync(string currentUserId, string otherUserId)
        {
            var query = _messageRepository
                .GetConversationQueryable(currentUserId, otherUserId)
                .Where(m => m.ReceiverId == currentUserId && !m.IsRead);

            var unread = await query.ToListAsync();
            if (unread.Count == 0) return 0;

            foreach (var m in unread)
            {
                m.IsRead = true;
            }

            await _messageRepository.UpdateRangeAsync(unread);
            return unread.Count;
        }

        private static (string first, string second) NormalizePair(string a, string b)
        {
            return string.CompareOrdinal(a, b) <= 0 ? (a, b) : (b, a);
        }

        #endregion
    }
}


