using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using VeterinerKlinigi.ViewModels;
using VeterinerKlinigi.Data;
using Microsoft.EntityFrameworkCore;

namespace VeterinerKlinigi.Controllers;

public class AccountController : Controller
{
    private readonly UserManager<IdentityUser> _userManager;
    private readonly SignInManager<IdentityUser> _signInManager;
    private readonly RoleManager<IdentityRole> _roleManager;
    private readonly AppDbContext _db;
    private readonly IConfiguration _configuration;

    public AccountController(UserManager<IdentityUser> userManager,
        SignInManager<IdentityUser> signInManager,
        RoleManager<IdentityRole> roleManager, AppDbContext db,
        IConfiguration configuration)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _roleManager = roleManager;
        _db = db;
        _configuration = configuration;
    }

    [AllowAnonymous, HttpGet]
    public IActionResult Login()
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            if (User.IsInRole("Admin")) return RedirectToAction("Index", "Admin");
            if (User.IsInRole("Veteriner")) return RedirectToAction("Index", "Veteriner");
            if (User.IsInRole("Üye")) return RedirectToAction("Index", "Uye");
            return RedirectToAction("Index", "Home");
        }
        return View(new LoginViewModel());
    }

    [AllowAnonymous, HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        if (!ModelState.IsValid) return View(model);
        var user = await _userManager.FindByEmailAsync(model.Email.Trim());
        if (user != null)
        {
            var result = await _signInManager.PasswordSignInAsync(user,
                model.Password, model.RememberMe, lockoutOnFailure: true);
            if (result.Succeeded)
            {
                if (await _userManager.IsInRoleAsync(user, "Admin"))
                    return RedirectToAction("Index", "Admin");
                if (await _userManager.IsInRoleAsync(user, "Veteriner"))
                    return RedirectToAction("Index", "Veteriner");
                if (await _userManager.IsInRoleAsync(user, "Üye"))
                    return RedirectToAction("Index", "Uye");
                return RedirectToAction("Index", "Home");
            }
        }
        ModelState.AddModelError(string.Empty, "Giriş başarısız. Bilgilerinizi kontrol edin veya daha sonra tekrar deneyin.");
        return View(model);
    }

    [AllowAnonymous, HttpGet]
    public IActionResult Register()
    {
        if (User.Identity?.IsAuthenticated == true) return RedirectToAction(nameof(Login));
        return View(new RegisterViewModel());
    }

    [AllowAnonymous, HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterViewModel model)
    {
        if (User.Identity?.IsAuthenticated == true) return RedirectToAction(nameof(Login));
        if (!ModelState.IsValid) return View(model);

        var email = model.Email.Trim();
        // Public registration never creates a staff account.
        if (string.Equals(email, _configuration["DemoAccounts:Admin:Email"]?.Trim(), StringComparison.OrdinalIgnoreCase)
            || string.Equals(email, "veteriner@example.test", StringComparison.OrdinalIgnoreCase)
            || string.Equals(email, "uye@example.test", StringComparison.OrdinalIgnoreCase))
        {
            ModelState.AddModelError(nameof(model.Email), "Bu e-posta adresi kullanılamıyor.");
            return View(model);
        }

        if (!await _roleManager.RoleExistsAsync("Üye"))
        {
            ModelState.AddModelError(string.Empty, "Üyelik şu anda kullanılamıyor. Lütfen daha sonra tekrar deneyin.");
            return View(model);
        }

        if (await _userManager.FindByEmailAsync(email) != null)
        {
            ModelState.AddModelError(nameof(model.Email), "Bu e-posta adresi kullanılamıyor.");
            return View(model);
        }

        // Keep creation and role assignment together: a failed role assignment rolls back the new user.
        await using var transaction = await _db.Database.BeginTransactionAsync();
        var user = new IdentityUser { UserName = email, Email = email };
        try
        {
            var result = await _userManager.CreateAsync(user, model.Password);
            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                {
                    var message = error.Code switch
                    {
                        "DuplicateUserName" or "DuplicateEmail" => "Bu e-posta adresi kullanılamıyor.",
                        "InvalidUserName" or "InvalidEmail" => "Geçerli bir e-posta adresi giriniz.",
                        _ when error.Code.StartsWith("Password", StringComparison.Ordinal) => "Şifreniz belirtilen güvenlik koşullarına uygun olmalıdır.",
                        _ => "Hesap oluşturulamadı. Bilgilerinizi kontrol edin."
                    };
                    ModelState.AddModelError(string.Empty, message);
                }
                return View(model);
            }

            var roleResult = await _userManager.AddToRoleAsync(user, "Üye");
            if (!roleResult.Succeeded)
            {
                ModelState.AddModelError(string.Empty, "Üyelik tamamlanamadı. Lütfen tekrar deneyin.");
                return View(model);
            }
            await transaction.CommitAsync();
        }
        catch (DbUpdateException)
        {
            ModelState.AddModelError(string.Empty, "Hesap oluşturulamadı. Lütfen tekrar deneyin.");
            return View(model);
        }

        TempData["RegistrationSuccess"] = "Hesabınız oluşturuldu. Şimdi giriş yapabilirsiniz.";
        return RedirectToAction(nameof(Login));
    }

    [Authorize, HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await _signInManager.SignOutAsync();
        return RedirectToAction("Index", "Home");
    }

    [AllowAnonymous, HttpGet]
    public IActionResult AccessDenied() => View();
}
