using ChatApp.Domain.Entities;
using ChatApp.Domain.Helpers;

namespace ChatApp.Domain.Interfaces.IRepositories
{
    public interface IMessageRepository : IGenericRepositoryAsync<Message>
    {
        IQueryable<Message> GetConversationQueryable(string userIdA, string userIdB);
        IQueryable<UnreadCountResult> GetUnreadCountsForReceiver(string receiverId);
    }
}


