using ChatApp.Application.Bases;
using ChatApp.Application.Features.Messages.Queries.Models;
using ChatApp.Domain.Entities;
using ChatApp.Domain.Interfaces.IServices;
using MediatR;

namespace ChatApp.Application.Features.Messages.Queries.Handlers
{
    public class GetConversationQueryHandler : ResponseHandler, IRequestHandler<GetConversationQuery, Response<List<Message>>>
    {
        private readonly IMessageService _messageService;
        private readonly ICurrentUserService _currentUserService;

        public GetConversationQueryHandler(IMessageService messageService, ICurrentUserService currentUserService)
        {
            _messageService = messageService;
            _currentUserService = currentUserService;
        }

        public async Task<Response<List<Message>>> Handle(GetConversationQuery request, CancellationToken cancellationToken)
        {
            var currentUserId = _currentUserService.GetUserId();
            if (string.IsNullOrEmpty(currentUserId))
                return Unauthorized<List<Message>>("Unauthorized");

            if (string.IsNullOrWhiteSpace(request.OtherUserId))
                return BadRequest<List<Message>>("OtherUserId is required");

            var messages = await _messageService.GetConversationAsync(currentUserId, request.OtherUserId);
            return Success(messages);
        }
    }
}


