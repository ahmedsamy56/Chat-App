using ChatApp.Application.Bases;
using ChatApp.Domain.Helpers.Auth;
using MediatR;

namespace ChatApp.Application.Features.Auth.Commands.Models
{
    public class RefreshTokenCommand : IRequest<Response<AuthResponse>>
    {
        public string AccessToken { get; set; }
        public string RefreshToken { get; set; }
    }
}
