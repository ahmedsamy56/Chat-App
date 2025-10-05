using ChatApp.Application.Bases;
using ChatApp.Domain.Helpers.Auth;
using MediatR;

namespace ChatApp.Application.Features.Auth.Commands.Models
{
    public class LoginCommand : IRequest<Response<AuthResponse>>
    {
        public string Email { get; set; }
        public string Password { get; set; }
    }
}
