using ChatApp.Application.Bases;
using ChatApp.Application.Features.Auth.Commands.Models;
using ChatApp.Domain.Helpers.Auth;
using ChatApp.Domain.Interfaces.IServices;
using MediatR;

namespace ChatApp.Application.Features.Auth.Commands.Handlers
{
    public class AuthCommandHandler : ResponseHandler,
        IRequestHandler<LoginCommand, Response<AuthResponse>>,
        IRequestHandler<RefreshTokenCommand, Response<AuthResponse>>
    {
        private readonly IAuthService _authService;

        public AuthCommandHandler(IAuthService authService)
        {
            _authService = authService;
        }

        public async Task<Response<AuthResponse>> Handle(LoginCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var result = await _authService.LoginAsync(request.Email, request.Password);
                return Success(result, "Login successful");
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized<AuthResponse>(ex.Message);
            }
            catch (Exception ex)
            {
                return BadRequest<AuthResponse>("Login failed. Please try again.");
            }
        }

        public async Task<Response<AuthResponse>> Handle(RefreshTokenCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var result = await _authService.RefreshTokenAsync(request.AccessToken, request.RefreshToken);
                return Success(result, "Token refreshed successfully");
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized<AuthResponse>(ex.Message);
            }
            catch (Exception ex)
            {
                return BadRequest<AuthResponse>("Token refresh failed. Please try again.");
            }
        }
    }
}
