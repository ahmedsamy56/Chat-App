using ChatApp.Application.Bases;
using ChatApp.Domain.Entities;
using MediatR;

namespace ChatApp.Application.Features.Messages.Queries.Models
{
    public class GetConversationQuery : IRequest<Response<List<Message>>>
    {
        public string OtherUserId { get; set; }
    }
}


