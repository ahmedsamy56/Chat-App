using ChatApp.Domain.Entities;

namespace ChatApp.Domain.Interfaces.IRepositories
{
    public interface IFriendRepository : IGenericRepositoryAsync<Friend>
    {
        Task<Friend?> GetByUsersAsync(string userIdA, string userIdB);
        IQueryable<Friend> QueryByUser(string userId);
    }
}


