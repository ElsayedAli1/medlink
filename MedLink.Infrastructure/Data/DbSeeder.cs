using MedLink.Application.Constants;
using MedLink.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;

namespace MedLink.Infrastructure.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(IServiceProvider services)
    {
        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();

        // 1) الأدوار
        foreach (var role in Roles.All)
        {
            if (!await roleManager.RoleExistsAsync(role))
                await roleManager.CreateAsync(new IdentityRole(role));
        }

        // 2) أول Admin
        const string adminNationalId = "29001010000001";
        var admin = await userManager.FindByNameAsync(adminNationalId);

        if (admin is null)
        {
            admin = new ApplicationUser
            {
                UserName = adminNationalId,
                Email = "admin@medlink.com",
                FullName = "System Admin",
                NationalId = adminNationalId,
                EmailConfirmed = true,
                IsActive = true
            };

            var result = await userManager.CreateAsync(admin, "Admin@12345");
            if (result.Succeeded)
                await userManager.AddToRoleAsync(admin, Roles.Admin);
        }
    }
}