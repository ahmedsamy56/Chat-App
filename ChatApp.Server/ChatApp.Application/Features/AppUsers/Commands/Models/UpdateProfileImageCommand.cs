using ChatApp.Application.Bases;
using MediatR;
using Microsoft.AspNetCore.Http;

namespace ChatApp.Application.Features.AppUsers.Commands.Models
{
    public class UpdateProfileImageCommand : IRequest<Response<string>>
    {
        public IFormFile ImageFile { get; set; } = null!;
    }
}
