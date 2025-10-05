using ChatApp.Domain.Entities;

namespace ChatApp.Domain.Interfaces.IServices
{
    public interface IMessageService
    {
        Task<Message> SendMessageAsync(string senderId, string receiverId, string content);
        Task<List<Message>> GetConversationAsync(string currentUserId, string otherUserId);
        Task<int> MarkAsReadAsync(string currentUserId, string otherUserId);
    }
}


