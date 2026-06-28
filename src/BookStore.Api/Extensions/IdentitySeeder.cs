using BookStore.Business.Constants;
using BookStore.Entities.Concrete;
using Microsoft.AspNetCore.Identity;

namespace BookStore.Api.Extensions;

public static class IdentitySeeder
{
    public static async Task SeedIdentityAsync(
        this IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();

        var roleManager = scope.ServiceProvider
            .GetRequiredService<RoleManager<IdentityRole>>();

        var userManager = scope.ServiceProvider
            .GetRequiredService<UserManager<ApplicationUser>>();

        var configuration = scope.ServiceProvider
            .GetRequiredService<IConfiguration>();

        string[] roles =
        [
            RoleConstant.Admin,
            RoleConstant.User
        ];

        foreach (var role in roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(new IdentityRole(role));
            }
        }

        var adminEmail = configuration["SeedAdmin:Email"];
        var adminPassword = configuration["SeedAdmin:Password"];
        var firstName = configuration["SeedAdmin:FirstName"] ?? "System";
        var lastName = configuration["SeedAdmin:LastName"] ?? "Admin";

        if (string.IsNullOrWhiteSpace(adminEmail) ||
            string.IsNullOrWhiteSpace(adminPassword))
        {
            return;
        }

        var adminUser = await userManager.FindByEmailAsync(adminEmail);

        if (adminUser is null)
        {
            adminUser = new ApplicationUser
            {
                FirstName = firstName,
                LastName = lastName,
                Email = adminEmail,
                UserName = adminEmail,
                EmailConfirmed = true
            };

            var createResult = await userManager.CreateAsync(
                adminUser,
                adminPassword);

            if (!createResult.Succeeded)
            {
                var errors = string.Join(
                    " | ",
                    createResult.Errors.Select(error => error.Description));

                throw new InvalidOperationException(
                    $"Admin kullanıcı oluşturulamadı: {errors}");
            }
        }

        if (!await userManager.IsInRoleAsync(adminUser, RoleConstant.Admin))
        {
            await userManager.AddToRoleAsync(adminUser, RoleConstant.Admin);
        }
    }
}