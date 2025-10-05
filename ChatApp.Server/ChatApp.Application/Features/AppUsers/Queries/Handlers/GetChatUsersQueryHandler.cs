using ChatApp.Application.Bases;
using ChatApp.Application.Features.AppUsers.Queries.Models;
using ChatApp.Domain.Helpers.Auth;
using ChatApp.Domain.Interfaces.IServices;
using MediatR;

namespace ChatApp.Application.Features.AppUsers.Queries.Handlers
{
    public class GetChatUsersQueryHandler : ResponseHandler, IRequestHandler<GetChatUsersQuery, Response<List<UserInfo>>>,
                                                             IRequestHandler<SearchNewUsersQuery, Response<List<UserInfo>>>,
                                                             IRequestHandler<SearchUsersQuery, Response<List<UserInfo>>>
    {
        private readonly IAppUserService _appUserService;

        public GetChatUsersQueryHandler(IAppUserService appUserService)
        {
            _appUserService = appUserService;
        }

        public async Task<Response<List<UserInfo>>> Handle(GetChatUsersQuery request, CancellationToken cancellationToken)
        {
            var users = await _appUserService.GetUsersForChatAsync();
            return Success(users);
        }
        public async Task<Response<List<UserInfo>>> Handle(SearchNewUsersQuery request, CancellationToken cancellationToken)
        {
            var users = await _appUserService.SearchNewUsersAsync(request.Term);
            return Success(users);
        }
        public async Task<Response<List<UserInfo>>> Handle(SearchUsersQuery request, CancellationToken cancellationToken)
        {
            var users = await _appUserService.SearchUsersAsync(request.Term);
            return Success(users);
        }
    }
}


