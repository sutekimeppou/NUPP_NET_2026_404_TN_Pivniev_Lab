using Library.Infrastructure.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;

namespace Library.Infrastructure;

public static class IdentitySeed
{
    public static readonly string[] Roles = ["Reader", "Librarian", "Admin"];

    public static async Task InitializeAsync(IServiceProvider services, string? demoPassword)
    {
        var roles = services.GetRequiredService<RoleManager<IdentityRole>>();
        var users = services.GetRequiredService<UserManager<AppUser>>();
        foreach (string role in Roles)
        {
            if (!await roles.RoleExistsAsync(role))
            {
                Check(await roles.CreateAsync(new IdentityRole(role)));
            }
        }
        if (string.IsNullOrWhiteSpace(demoPassword)) return;
        foreach (string role in Roles)
        {
            string email = $"{role.ToLowerInvariant()}@example.com";
            AppUser? user = await users.FindByEmailAsync(email);
            if (user is null)
            {
                user = new AppUser { UserName = email, Email = email, DisplayName = role };
                Check(await users.CreateAsync(user, demoPassword));
            }
            if (!await users.IsInRoleAsync(user, role))
            {
                Check(await users.AddToRoleAsync(user, role));
            }
        }
    }

    private static void Check(IdentityResult result)
    {
        if (!result.Succeeded)
        {
            throw new InvalidOperationException(string.Join("; ", result.Errors.Select(e => e.Description)));
        }
    }
}
