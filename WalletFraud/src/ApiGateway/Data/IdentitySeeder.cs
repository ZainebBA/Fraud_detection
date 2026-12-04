using ApiGateway.Models;
using Microsoft.AspNetCore.Identity;

namespace ApiGateway.Data;

public static class IdentitySeeder
{
    public static async Task SeedAsync(IServiceProvider sp)
    {
        var roleManager = sp.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = sp.GetRequiredService<UserManager<ApplicationUser>>();

        foreach (var role in new[] { "Client", "Analyste", "Admin" })
        {
            if (!await roleManager.RoleExistsAsync(role))
                await roleManager.CreateAsync(new IdentityRole(role));
        }

        await CreateUserAsync(userManager, "client@test.com", "Client123!", "Client");
        await CreateUserAsync(userManager, "analyste@test.com", "Analyste123!", "Analyste");
        await CreateUserAsync(userManager, "admin@test.com", "Admin123!", "Admin");
    }

    private static async Task CreateUserAsync(UserManager<ApplicationUser> users, string email, string password, string role)
    {
        if (await users.FindByEmailAsync(email) is not null) return;

        var user = new ApplicationUser { UserName = email, Email = email, EmailConfirmed = true };
        var result = await users.CreateAsync(user, password);
        if (result.Succeeded) await users.AddToRoleAsync(user, role);
    }
}