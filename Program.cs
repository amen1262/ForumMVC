using System.Security.Claims;
using ForumMVC.Data;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddSingleton<InMemoryAccountStore>();
builder.Services.AddSingleton<IForumRepository>(serviceProvider =>
    new InMemoryForumRepository(serviceProvider.GetRequiredService<InMemoryAccountStore>()));
builder.Services
    .AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.Cookie.Name = "OpenTalk.Auth";
        options.Cookie.HttpOnly = true;
        options.Cookie.SameSite = SameSiteMode.Lax;
        options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
        options.SlidingExpiration = true;
        options.LoginPath = "/Account/Login";
        options.AccessDeniedPath = "/Account/AccessDenied";
        options.Events.OnValidatePrincipal = async context =>
        {
            var accountStore = context.HttpContext.RequestServices
                .GetRequiredService<InMemoryAccountStore>();
            var userIdClaim = context.Principal?.FindFirstValue(ClaimTypes.NameIdentifier);
            var account = int.TryParse(userIdClaim, out var userId)
                ? accountStore.FindById(userId)
                : null;
            var roleClaim = context.Principal?.FindFirstValue(ClaimTypes.Role);
            if (account is null ||
                account.Statut != ForumMVC.Models.StatutCompte.Actif ||
                !string.Equals(roleClaim, account.Role.ToString(), StringComparison.Ordinal))
            {
                context.RejectPrincipal();
                await context.HttpContext.SignOutAsync(
                    CookieAuthenticationDefaults.AuthenticationScheme);
            }
        };
    });
builder.Services.AddAuthorization();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
