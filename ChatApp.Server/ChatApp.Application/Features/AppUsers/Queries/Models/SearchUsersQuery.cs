using ChatApp.Application.Bases;
using ChatApp.Domain.Helpers.Auth;
using MediatR;

namespace ChatApp.Application.Features.AppUsers.Queries.Models
{
    public class SearchUsersQuery : IRequest<Response<List<UserInfo>>>
    {
        public string Term { get; set; } = string.Empty;
    }
}


