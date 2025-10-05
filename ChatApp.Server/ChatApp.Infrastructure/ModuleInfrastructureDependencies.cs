using ChatApp.Domain.Interfaces.IRepositories;
using ChatApp.Domain.Interfaces.IServices;
using ChatApp.Infrastructure.Repositories;
using ChatApp.Infrastructure.Services;
using Microsoft.Extensions.DependencyInjection;

namespace ChatApp.Infrastructure
{
    public static class ModuleInfrastructureDependencies
    {
        public static IServiceCollection AddInfrastructureDependencies(this IServiceCollection services)
        {
            services.AddTransient<IFileService, FileService>();
            services.AddTransient<IAppUserService, AppUserService>();
            services.AddTransient<IAuthService, AuthService>();
            services.AddTransient<ICurrentUserService, CurrentUserService>();
            services.AddTransient<IMessageService, MessageService>();




            // Repositories
            services.AddTransient<IFriendRepository, FriendRepository>();
            services.AddTransient<IRefreshTokenRepository, RefreshTokenRepository>();
            services.AddTransient<IMessageRepository, MessageRepository>();

            services.AddTransient(typeof(IGenericRepositoryAsync<>), typeof(GenericRepositoryAsync<>));
            return services;
        }
    }
}
