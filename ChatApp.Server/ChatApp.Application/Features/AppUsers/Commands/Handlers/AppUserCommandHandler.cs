using AutoMapper;
using ChatApp.Application.Bases;
using ChatApp.Application.Features.AppUsers.Commands.Models;
using ChatApp.Domain.Entities;
using ChatApp.Domain.Interfaces.IServices;
using MediatR;

namespace ChatApp.Application.Features.AppUsers.Commands.Handlers
{
    public class AppUserCommandHandler : ResponseHandler, IRequestHandler<AddAppUserCommand, Response<string>>,
                                                          IRequestHandler<ChangePasswordCommand, Response<string>>,
                                                          IRequestHandler<UpdateProfileImageCommand, Response<string>>,
                                                          IRequestHandler<UpdateProfileCommand, Response<string>>
    {
        #region Fields
        private readonly IAppUserService _appUserService;
        private readonly IMapper _mapper;
        #endregion

        #region Constructors
        public AppUserCommandHandler(IMapper mapper, IAppUserService appUserService)
        {
            _mapper = mapper;
            _appUserService = appUserService;
        }

        #endregion

        public async Task<Response<string>> Handle(AddAppUserCommand request, CancellationToken cancellationToken)
        {
            var UserMapping = _mapper.Map<AppUser>(request);
            var createResult = await _appUserService.AddUserAsync(UserMapping, request.Password, request.ProfileImageFile);

            switch (createResult)
            {
                case "EmailIsExist":
                    return BadRequest<string>("This email is already in use.");

                case "Failed":
                    return BadRequest<string>("Registration failed. Please try again.");

                case "Success":
                    return Success<string>("");

                default:
                    return BadRequest<string>(createResult);
            }
        }

        public async Task<Response<string>> Handle(ChangePasswordCommand request, CancellationToken cancellationToken)
        {
            var result = await _appUserService.ChangePasswordAsync(request.CurrentPassword, request.NewPassword);

            if (result == "Success")
                return Success("Password changed successfully");
            else
                return BadRequest<string>(result);
        }

        public async Task<Response<string>> Handle(UpdateProfileImageCommand request, CancellationToken cancellationToken)
        {
            var result = await _appUserService.UpdateProfileImageAsync(request.ImageFile);
            if (result.StartsWith("/Users/"))
                return Success(result);
            else
                return BadRequest<string>(result);
        }

        public async Task<Response<string>> Handle(UpdateProfileCommand request, CancellationToken cancellationToken)
        {
            var result = await _appUserService.UpdateProfileAsync(request.FullName, request.PhoneNumber);
            if (result == "Success")
                return Success(result);
            else
                return BadRequest<string>(result);
        }


    }
}
