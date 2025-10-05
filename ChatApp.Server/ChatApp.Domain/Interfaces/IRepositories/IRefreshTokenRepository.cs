using ChatApp.Domain.Entities;

namespace ChatApp.Domain.Interfaces.IRepositories
{
    public interface IRefreshTokenRepository : IGenericRepositoryAsync<RefreshToken>
    {
    }
}
