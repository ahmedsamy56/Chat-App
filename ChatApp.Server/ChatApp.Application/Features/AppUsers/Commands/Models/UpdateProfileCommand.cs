using ChatApp.Application.Bases;
using MediatR;

namespace ChatApp.Application.Features.AppUsers.Commands.Models
{
    public class UpdateProfileCommand : IRequest<Response<string>>
    {
        public string FullName { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
    }
}
