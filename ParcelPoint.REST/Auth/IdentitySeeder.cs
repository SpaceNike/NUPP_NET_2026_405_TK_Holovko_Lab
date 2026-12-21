using Microsoft.AspNetCore.Identity;
using ParcelPoint.Infrastructure.Models;

namespace ParcelPoint.REST.Auth;

public static class IdentitySeeder
{
    // Створює ролі та першого адміністратора (дані беруться з конфігурації)
    public static async Task SeedAsync(IServiceProvider services, IConfiguration config)
    {
        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
        foreach (var role in Roles.All)
            if (!await roleManager.RoleExistsAsync(role))
                await roleManager.CreateAsync(new IdentityRole(role));

        var email = config["SeedAdmin:Email"];
        var password = config["SeedAdmin:Password"];
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password)) return;

        var userManager = services.GetRequiredService<UserManager<UserModel>>();
        if (await userManager.FindByEmailAsync(email) != null) return;
        var admin = new UserModel { UserName = email, Email = email, EmailConfirmed = true, FullName = "Адміністратор ParcelPoint" };
        var result = await userManager.CreateAsync(admin, password);
        if (result.Succeeded) await userManager.AddToRoleAsync(admin, Roles.Admin);
    }
}
