using ChatApp.Api.BaseController;
using ChatApp.Application.Features.AppUsers.Commands.Models;
using ChatApp.Application.Features.AppUsers.Queries.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ChatApp.Api.Controllers
{
    [Route("api/[controller]")]
    public class AppUserController : AppControllerBase
    {
        [AllowAnonymous]
        [HttpPost("register")]
        public async Task<IActionResult> Create([FromForm] AddAppUserCommand request)
        {
            var response = await Mediator.Send(request);
            return NewResult(response);
        }

        [Authorize]
        [HttpGet("chat-users")]
        public async Task<IActionResult> GetChatUsers()
        {
            var response = await Mediator.Send(new GetChatUsersQuery());
            return NewResult(response);
        }

        [Authorize]
        [HttpGet("search")]
        public async Task<IActionResult> Search([FromQuery] string term)
        {
            var response = await Mediator.Send(new SearchUsersQuery { Term = term });
            return NewResult(response);
        }

        [Authorize]
        [HttpGet("search-new")]
        public async Task<IActionResult> SearchNew([FromQuery] string term)
        {
            var response = await Mediator.Send(new SearchNewUsersQuery { Term = term });
            return NewResult(response);
        }

        [Authorize]
        [HttpPut("profile")]
        public async Task<IActionResult> UpdateProfile([FromBody] UpdateProfileCommand request)
        {
            var response = await Mediator.Send(request);
            return NewResult(response);
        }

        [Authorize]
        [HttpPut("profile-image")]
        public async Task<IActionResult> UpdateProfileImage([FromForm] UpdateProfileImageCommand request)
        {
            var response = await Mediator.Send(request);
            return NewResult(response);
        }

        [Authorize]
        [HttpPut("change-password")]
        public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordCommand request)
        {
            var response = await Mediator.Send(request);
            return NewResult(response);
        }
    }
}
