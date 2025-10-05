using ChatApp.Application.Bases;
using ChatApp.Domain.Entities;
using MediatR;

namespace ChatApp.Application.Features.Messages.Commands.Models
{
    public class SendMessageCommand : IRequest<Response<Message>>
    {
        public string ReceiverId { get; set; }
        public string Content { get; set; }
    }
}


