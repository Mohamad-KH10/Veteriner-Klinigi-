using Microsoft.AspNetCore.Identity;

namespace VeterinerKlinigi.Data;

public static class IdentitySeeder
{
    public static async Task SeedAsync(IServiceProvider services, IConfiguration configuration, bool development)
    {
        using var scope = services.CreateScope();
        var roles = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var users = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();
        foreach (var role in new[] { "Admin", "Veteriner", "Üye" })
            if (!await roles.RoleExistsAsync(role)) Check(await roles.CreateAsync(new IdentityRole(role)), "Rol oluşturma");
        if (!development) return;
        // Evaluation-only exception is local, opt-in, and applies exclusively to the configured Admin.
        // The public registration and all other accounts retain the normal password policy.
        var evaluation=configuration.GetValue<bool>("Evaluation:Enabled");
        if(evaluation && !(configuration["DemoAccounts:Admin:Email"]?.Trim().EndsWith("@sakarya.edu.tr",StringComparison.OrdinalIgnoreCase) ?? false))
            throw new InvalidOperationException("Değerlendirme modu için üniversite Admin e-postasını yerel User Secrets içinde tanımlayınız.");
        await CreateAsync(users, configuration["DemoAccounts:Admin:Email"], configuration["DemoAccounts:Admin:Password"], "Admin", evaluation);
        await CreateAsync(users, "veteriner@example.test", configuration["DemoAccounts:Veteriner:Password"], "Veteriner", false);
        await CreateAsync(users, "uye@example.test", configuration["DemoAccounts:Uye:Password"], "Üye", false);
    }
    private static async Task CreateAsync(UserManager<IdentityUser> users, string? email, string? password, string role, bool evaluation)
    {
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password)) return;
        email=email.Trim();
        var existing=await users.FindByEmailAsync(email);
        if(existing!=null)
        {
            if(!await users.IsInRoleAsync(existing,role))throw new InvalidOperationException($"Test hesabının rolü uyuşmuyor: {role}");
            if(evaluation && role=="Admin" && !await users.CheckPasswordAsync(existing,password))
            {
                existing.PasswordHash=users.PasswordHasher.HashPassword(existing,password);
                Check(await users.UpdateSecurityStampAsync(existing),"Yerel değerlendirme hesabı güncelleme");
            }
            return;
        }
        var user=new IdentityUser{UserName=email,Email=email,EmailConfirmed=true};
        if(evaluation && role=="Admin")
        {
            user.PasswordHash=users.PasswordHasher.HashPassword(user,password);
            Check(await users.CreateAsync(user),"Yerel değerlendirme hesabı oluşturma");
        }
        else Check(await users.CreateAsync(user,password),$"Test hesabı oluşturma ({role})");
        Check(await users.AddToRoleAsync(user,role),$"Rol atama ({role})");
    }
    private static void Check(IdentityResult result,string operation)
    {
        if(!result.Succeeded)throw new InvalidOperationException(operation+": "+string.Join(", ",result.Errors.Select(e=>e.Code)));
    }
}
