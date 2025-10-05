using ChatApp.Application.Bases;
using MediatR;

namespace ChatApp.Application.Features.AppUsers.Commands.Models
{
    public class ChangePasswordCommand : IRequest<Response<string>>
    {
        public string CurrentPassword { get; set; } = string.Empty;
        public string NewPassword { get; set; } = string.Empty;
        public string ConfirmPassword { get; set; } = string.Empty;
    }
}
