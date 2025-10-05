using ChatApp.Domain.Entities;
using ChatApp.Domain.Helpers;
using ChatApp.Domain.Interfaces.IRepositories;
using ChatApp.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace ChatApp.Infrastructure.Repositories
{
    public class MessageRepository : GenericRepositoryAsync<Message>, IMessageRepository
    {
        #region Fields
        private DbSet<Message> messages;
        #endregion

        #region Constructors
        public MessageRepository(AppDbContext dbContext) : base(dbContext)
        {
            messages = dbContext.Set<Message>();
        }
        #endregion

        #region Functions      
        public IQueryable<Message> GetConversationQueryable(string userIdA, string userIdB)
        {
            return messages
                .AsNoTracking()
                .Where(m => (m.SenderId == userIdA && m.ReceiverId == userIdB) || (m.SenderId == userIdB && m.ReceiverId == userIdA))
                .OrderBy(m => m.CreatedDate);
        }

        public IQueryable<UnreadCountResult> GetUnreadCountsForReceiver(string receiverId)
        {
            return messages
                .AsNoTracking()
                .Where(m => m.ReceiverId == receiverId && !m.IsRead)
                .GroupBy(m => m.SenderId!)
                .Select(g => new UnreadCountResult
                {
                    SenderId = g.Key,
                    Count = g.Count()
                });
        }
        #endregion
    }
}


