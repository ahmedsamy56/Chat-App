using ChatApp.Application.Bases;
using ChatApp.Domain.Helpers.Auth;
using MediatR;

namespace ChatApp.Application.Features.AppUsers.Queries.Models
{
    public class GetChatUsersQuery : IRequest<Response<List<UserInfo>>>
    {
    }
}


