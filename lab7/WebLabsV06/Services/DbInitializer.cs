using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using WebLabsV06.DAL.Data;
using WebLabsV06.DAL.Entities;

namespace WebLabsV06.Services;

/// <summary>
/// Первоначальное заполнение базы данных: роль admin и два пользователя.
/// </summary>
public static class DbInitializer
{
    public static async Task Seed(
        ApplicationDbContext context,
        UserManager<ApplicationUser> userManager,
        RoleManager<IdentityRole> roleManager)
    {
        // Применить миграции (БД будет создана, если её ещё нет).
        context.Database.Migrate();

        // Роль admin
        if (!await roleManager.RoleExistsAsync("admin"))
        {
            await roleManager.CreateAsync(new IdentityRole
            {
                Name = "admin",
                NormalizedName = "ADMIN"
            });
        }

        // Два пользователя с простыми паролями
        await CreateUserAsync(userManager, "user@mail.ru");
        await CreateUserAsync(userManager, "admin@mail.ru");

        // Назначить роль admin
        var admin = await userManager.FindByEmailAsync("admin@mail.ru");
        if (admin is not null && !await userManager.IsInRoleAsync(admin, "admin"))
        {
            await userManager.AddToRoleAsync(admin, "admin");
        }
    }

    private static async Task CreateUserAsync(
        UserManager<ApplicationUser> userManager, string email)
    {
        if (await userManager.FindByEmailAsync(email) is not null)
        {
            return;
        }

        var user = new ApplicationUser
        {
            Email = email,
            UserName = email,
            EmailConfirmed = true
        };

        await userManager.CreateAsync(user, "123456");
    }
}
