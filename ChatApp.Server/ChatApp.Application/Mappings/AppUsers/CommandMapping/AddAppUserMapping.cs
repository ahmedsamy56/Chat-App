using ChatApp.Application.Features.AppUsers.Commands.Models;
using ChatApp.Domain.Entities;

namespace ChatApp.Application.Mappings.AppUsers
{
    public partial class AppUserProfile
    {
        public void AddAppUserMapping()
        {
            CreateMap<AddAppUserCommand, AppUser>()
            .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.Email))
            .ForMember(dest => dest.ProfileImage, opt => opt.Ignore());
        }
    }
}
