using InsureYouAI.Entities;
using Microsoft.AspNetCore.Identity;

namespace InsureYouAI.Services;

public static class AppRoles
{
    public const string Admin = "Admin";
}

public class AdminUserOptions
{
    public const string SectionName = "AdminUser";

    public string UserName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}

/// <summary>
/// Uygulama açılırken Admin rolünü oluşturur. "AdminUser" ayarları verilmişse
/// o kullanıcıyı oluşturur (yoksa) ve Admin rolüne ekler.
/// </summary>
public static class AdminSeeder
{
    public static async Task SeedAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var logger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>().CreateLogger(nameof(AdminSeeder));

        try
        {
            var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<AppUser>>();
            var options = scope.ServiceProvider.GetRequiredService<IConfiguration>()
                .GetSection(AdminUserOptions.SectionName).Get<AdminUserOptions>() ?? new AdminUserOptions();

            if (!await roleManager.RoleExistsAsync(AppRoles.Admin))
            {
                await roleManager.CreateAsync(new IdentityRole(AppRoles.Admin));
            }

            if (string.IsNullOrWhiteSpace(options.UserName))
            {
                logger.LogWarning("AdminUser:UserName tanımlı değil, admin kullanıcısı oluşturulmadı. README'deki kurulum adımlarına bakın.");
                return;
            }

            var user = await userManager.FindByNameAsync(options.UserName);
            if (user == null)
            {
                if (string.IsNullOrWhiteSpace(options.Password))
                {
                    logger.LogWarning("AdminUser:Password tanımlı değil, admin kullanıcısı oluşturulmadı.");
                    return;
                }

                user = new AppUser { UserName = options.UserName, Email = options.Email, Name = "Admin" };
                var result = await userManager.CreateAsync(user, options.Password);
                if (!result.Succeeded)
                {
                    logger.LogError("Admin kullanıcısı oluşturulamadı: {Errors}",
                        string.Join(", ", result.Errors.Select(e => e.Description)));
                    return;
                }
            }

            if (!await userManager.IsInRoleAsync(user, AppRoles.Admin))
            {
                await userManager.AddToRoleAsync(user, AppRoles.Admin);
            }
        }
        catch (Exception ex)
        {
            // Veritabanı henüz oluşturulmamışsa uygulama yine de açılsın
            logger.LogError(ex, "Admin rolü/kullanıcısı oluşturulurken hata oluştu. 'dotnet ef database update' çalıştırıldı mı?");
        }
    }
}
