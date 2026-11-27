using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using SocietyManager.Data;
using SocietyManager.Models;
using SocietyManager.Services;

var builder = WebApplication.CreateBuilder(args);

if (builder.Environment.IsDevelopment())
{
    var keyDirectory = Path.Combine(Path.GetTempPath(), "SocietyManager-DataProtection");
    Directory.CreateDirectory(keyDirectory);
    var dataProtection = builder.Services.AddDataProtection()
        .PersistKeysToFileSystem(new DirectoryInfo(keyDirectory));
    if (OperatingSystem.IsWindows())
        dataProtection.ProtectKeysWithDpapi();
}

// Add services to the container.
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString, sql =>
        sql.MigrationsHistoryTable("__EFMigrationsHistory", ApplicationDbContext.SchemaName)));
builder.Services.AddDatabaseDeveloperPageExceptionFilter();

builder.Services.AddDefaultIdentity<ApplicationUser>(options =>
    {
        options.SignIn.RequireConfirmedAccount = false;
        options.User.RequireUniqueEmail = true;
    })
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<ApplicationDbContext>();
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<TenantContext>();
builder.Services.AddScoped<OrganizationLogoStorage>();
builder.Services.AddScoped<ErrorTicketService>();
builder.Services.AddSingleton<IEmailSender, SmtpEmailSender>();
builder.Services.AddScoped<TenantClaimsPrincipalFactory>();
builder.Services.AddScoped<IUserClaimsPrincipalFactory<ApplicationUser>>(services =>
    services.GetRequiredService<TenantClaimsPrincipalFactory>());
builder.Services.AddControllersWithViews();

var app = builder.Build();

// Configure the HTTP request pipeline.
app.UseExceptionHandler("/Home/Error");
app.UseRouting();

app.Use(async (context, next) =>
{
    var path = context.Request.Path;
    var isLogin = path.StartsWithSegments("/Identity/Account/Login", StringComparison.OrdinalIgnoreCase);
    var isRegister = path.StartsWithSegments("/Identity/Account/Register", StringComparison.OrdinalIgnoreCase);
    if (isLogin || isRegister)
    {
        var db = context.RequestServices.GetRequiredService<ApplicationDbContext>();
        if (!await db.Users.AnyAsync())
        {
            context.Response.Redirect("/Setup");
            return;
        }

    }

    await next();
});

app.UseAuthentication();
app.Use(async (context, next) =>
{
    if (context.User.Identity?.IsAuthenticated == true
        && Guid.TryParse(context.User.FindFirstValue("organization_id"), out var organizationId)
        && context.User.FindFirstValue(ClaimTypes.NameIdentifier) is string userId)
    {
        var userManager = context.RequestServices.GetRequiredService<UserManager<ApplicationUser>>();
        var user = await userManager.FindByIdAsync(userId);
        if (user is null)
        {
            await context.SignOutAsync(IdentityConstants.ApplicationScheme);
            context.User = new ClaimsPrincipal(new ClaimsIdentity());
        }
        else
        {
            var principalFactory = context.RequestServices.GetRequiredService<TenantClaimsPrincipalFactory>();
            var principal = await principalFactory.CreateForOrganizationAsync(user, organizationId)
                ?? await principalFactory.CreateAsync(user);
            var currentTenantClaims = context.User.Claims
                .Where(claim => claim.Type is "organization_id" or "organization_role" or "organization_permission")
                .Select(claim => (claim.Type, claim.Value))
                .OrderBy(claim => claim.Type)
                .ThenBy(claim => claim.Value);
            var refreshedTenantClaims = principal.Claims
                .Where(claim => claim.Type is "organization_id" or "organization_role" or "organization_permission")
                .Select(claim => (claim.Type, claim.Value))
                .OrderBy(claim => claim.Type)
                .ThenBy(claim => claim.Value);
            if (!currentTenantClaims.SequenceEqual(refreshedTenantClaims))
            {
                var ticket = await context.AuthenticateAsync(IdentityConstants.ApplicationScheme);
                if (!ticket.Succeeded)
                    throw new InvalidOperationException("The authenticated session could not be refreshed.");
                await context.SignInAsync(IdentityConstants.ApplicationScheme, principal, ticket.Properties);
                context.User = principal;
            }
        }
    }

    await next();
});
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.MapRazorPages()
   .WithStaticAssets();

app.Run();
