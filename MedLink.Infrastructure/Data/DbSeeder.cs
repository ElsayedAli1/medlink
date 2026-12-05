using MedLink.Application.Constants;
using MedLink.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace MedLink.Infrastructure.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(IServiceProvider services)
    {
        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();
        var configuration = services.GetRequiredService<IConfiguration>();
        var adminPassword = configuration["Seed:AdminPassword"];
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
            if (string.IsNullOrWhiteSpace(adminPassword))
                throw new InvalidOperationException(
                    "Seed:AdminPassword غير مضبوط. ضيفه في User Secrets أو Environment Variables.");

            admin = new ApplicationUser
            {
                UserName = adminNationalId,
                Email = "admin@medlink.com",
                FullName = "System Admin",
                NationalId = adminNationalId,
                EmailConfirmed = true,
                IsActive = true
            };

            var result = await userManager.CreateAsync(admin, adminPassword);
            if (result.Succeeded)
                await userManager.AddToRoleAsync(admin, Roles.Admin);
        }
    }
}