using ChatApp.Domain.Helpers;
using Microsoft.AspNetCore.Identity;

namespace ChatApp.Infrastructure.Seeder
{
    public static class RoleSeeder
    {
        public static async Task SeedRolesAsync(RoleManager<IdentityRole> roleManager)
        {
            if (!await roleManager.RoleExistsAsync(SD.UserRole))
            {
                await roleManager.CreateAsync(new IdentityRole(SD.UserRole));
            }
        }
    }
}
