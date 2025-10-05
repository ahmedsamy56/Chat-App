using ChatApp.Domain.Entities;
using ChatApp.Domain.Interfaces.IRepositories;
using ChatApp.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace ChatApp.Infrastructure.Repositories
{
    public class RefreshTokenRepository : GenericRepositoryAsync<RefreshToken>, IRefreshTokenRepository
    {
        #region Fields
        private DbSet<RefreshToken> userRefreshToken;
        #endregion

        #region Constructors
        public RefreshTokenRepository(AppDbContext dbContext) : base(dbContext)
        {
            userRefreshToken = dbContext.Set<RefreshToken>();
        }
        #endregion

        #region Functions

        #endregion
    }
}
