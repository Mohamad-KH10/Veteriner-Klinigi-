using System.Globalization;
using Microsoft.AspNetCore.Authentication.BearerToken;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Localization;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinigi.Data;
using VeterinerKlinigi.Mcp;
using VeterinerKlinigi.Services;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<AppDbContext>(options => options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddIdentity<IdentityUser, IdentityRole>(options =>
{
    options.User.RequireUniqueEmail = true;
    options.Password.RequiredLength = 8;
}).AddEntityFrameworkStores<AppDbContext>().AddDefaultTokenProviders();
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login";
    options.AccessDeniedPath = "/Account/AccessDenied";
});
// Opaque, short-lived bearer tokens are issued only to a signed-in member via POST + antiforgery.
builder.Services.AddAuthentication().AddBearerToken("McpBearer", options =>
{
    options.BearerTokenExpiration = TimeSpan.FromMinutes(30);
    options.RefreshTokenExpiration = TimeSpan.FromMinutes(30);
});
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("ClinicApi", policy => policy.AddAuthenticationSchemes(IdentityConstants.ApplicationScheme, "McpBearer").RequireAuthenticatedUser().RequireRole("Admin", "Veteriner", "Üye"));
    options.AddPolicy("McpMember", policy => policy.AddAuthenticationSchemes("McpBearer").RequireAuthenticatedUser().RequireRole("Üye"));
});
builder.Services.AddScoped<ClinicService>();
builder.Services.AddMcpServer().WithHttpTransport().WithTools<ClinicMcpTools>();
var app = builder.Build();
if (!app.Environment.IsDevelopment()) { app.UseExceptionHandler("/Home/Error"); app.UseHsts(); }
app.UseHttpsRedirection();
// HTML number/date inputs use invariant-style decimal points; Turkish labels are in the views.
app.UseRequestLocalization(new RequestLocalizationOptions { DefaultRequestCulture = new RequestCulture("en-US"), SupportedCultures = new[] { new CultureInfo("en-US") }, SupportedUICultures = new[] { new CultureInfo("en-US") }, RequestCultureProviders = [] });
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.MapStaticAssets();
app.MapControllers();
app.MapControllerRoute(name: "default", pattern: "{controller=Home}/{action=Index}/{id?}").WithStaticAssets();
app.MapMcp("/mcp").RequireAuthorization("McpMember");
await IdentitySeeder.SeedAsync(app.Services, app.Configuration, app.Environment.IsDevelopment());
app.Run();
