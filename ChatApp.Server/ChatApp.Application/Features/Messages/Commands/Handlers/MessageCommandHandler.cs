using ChatApp.Application.Bases;
using ChatApp.Application.Features.Messages.Commands.Models;
using ChatApp.Domain.Entities;
using ChatApp.Domain.Interfaces.IServices;
using MediatR;

namespace ChatApp.Application.Features.Messages.Commands.Handlers
{
    public class MessageCommandHandler : ResponseHandler, IRequestHandler<SendMessageCommand, Response<Message>>
    {
        private readonly IMessageService _messageService;
        private readonly ICurrentUserService _currentUserService;

        public MessageCommandHandler(IMessageService messageService, ICurrentUserService currentUserService)
        {
            _messageService = messageService;
            _currentUserService = currentUserService;
        }

        public async Task<Response<Message>> Handle(SendMessageCommand request, CancellationToken cancellationToken)
        {
            var senderId = _currentUserService.GetUserId();
            if (string.IsNullOrEmpty(senderId))
                return Unauthorized<Message>("Unauthorized");

            if (string.IsNullOrWhiteSpace(request.ReceiverId) || string.IsNullOrWhiteSpace(request.Content))
                return BadRequest<Message>("Receiver and content are required");

            var message = await _messageService.SendMessageAsync(senderId, request.ReceiverId, request.Content);
            return Success(message);
        }
    }
}


