using ChatApp.Domain.Entities;
using ChatApp.Domain.Interfaces.IRepositories;
using ChatApp.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace ChatApp.Infrastructure.Repositories
{
    public class FriendRepository : GenericRepositoryAsync<Friend>, IFriendRepository
    {
        #region Fields
        private DbSet<Friend> friends;
        #endregion

        #region Constructors
        public FriendRepository(AppDbContext dbContext) : base(dbContext)
        {
            friends = dbContext.Set<Friend>();
        }
        #endregion

        #region Functions
        private static (string first, string second) Normalize(string a, string b)
        {
            return string.CompareOrdinal(a, b) <= 0 ? (a, b) : (b, a);
        }

        public async Task<Friend?> GetByUsersAsync(string userIdA, string userIdB)
        {
            var (first, second) = Normalize(userIdA, userIdB);
            return await friends
                .AsNoTracking()
                .FirstOrDefaultAsync(f => f.UserId1 == first && f.UserId2 == second);
        }

        public IQueryable<Friend> QueryByUser(string userId)
        {
            return friends.AsNoTracking().Where(f => f.UserId1 == userId || f.UserId2 == userId);
        }
        #endregion
    }
}


