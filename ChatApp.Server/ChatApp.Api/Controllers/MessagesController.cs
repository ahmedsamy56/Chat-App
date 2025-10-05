using ChatApp.Api.BaseController;
using ChatApp.Application.Features.Messages.Queries.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ChatApp.Api.Controllers
{
    [Route("api/[controller]")]
    [Authorize]
    public class MessagesController : AppControllerBase
    {
        //    [HttpPost("send")]
        //    public async Task<IActionResult> Send([FromBody] SendMessageCommand request)
        //    {
        //        var response = await Mediator.Send(request);
        //        return NewResult(response);
        //    }

        [HttpGet("conversation")]
        public async Task<IActionResult> GetConversation([FromQuery] GetConversationQuery request)
        {
            var response = await Mediator.Send(request);
            return NewResult(response);
        }
    }
}


