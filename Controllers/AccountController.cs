using System.Security.Claims;
using ForumMVC.Data;
using ForumMVC.Models.ViewModels;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ForumMVC.Controllers;

[AllowAnonymous]
public class AccountController : Controller
{
    private readonly InMemoryAccountStore _accountStore;

    public AccountController(InMemoryAccountStore accountStore)
    {
        _accountStore = accountStore;
    }

    [HttpGet]
    public IActionResult Login(string? returnUrl = null)
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            return RedirectToAction("Index", "Home");
        }

        return View(new LoginViewModel { ReturnUrl = returnUrl });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var account = _accountStore.Authenticate(model.Identifier, model.Password);
        if (account is null)
        {
            ModelState.AddModelError(string.Empty, "Identifiants invalides ou compte inactif.");
            return View(model);
        }

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, account.Id.ToString()),
            new(ClaimTypes.Name, account.Pseudonyme),
            new(ClaimTypes.Email, account.Email),
            new(ClaimTypes.Role, account.Role.ToString())
        };
        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        var principal = new ClaimsPrincipal(identity);

        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            principal,
            new AuthenticationProperties { IsPersistent = false });

        if (!string.IsNullOrWhiteSpace(model.ReturnUrl) && Url.IsLocalUrl(model.ReturnUrl))
        {
            return LocalRedirect(model.ReturnUrl);
        }

        return RedirectToAction("Index", "Home");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        if (User.Identity?.IsAuthenticated != true)
        {
            return Challenge();
        }

        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction("Index", "Home");
    }

    [HttpGet]
    public IActionResult AccessDenied() => View();

    [HttpGet]
    public IActionResult Register()
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            return RedirectToAction("Index", "Home");
        }

        return View(new RegisterViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Register(RegisterViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var result = _accountStore.Register(model.Pseudonyme, model.Email, model.Password);
        switch (result)
        {
            case AccountRegistrationResult.PseudonymeAlreadyExists:
                ModelState.AddModelError(nameof(model.Pseudonyme), "Ce pseudonyme est déjà utilisé.");
                return View(model);
            case AccountRegistrationResult.EmailAlreadyExists:
                ModelState.AddModelError(nameof(model.Email), "Cette adresse e-mail est déjà utilisée.");
                return View(model);
            case AccountRegistrationResult.Created:
                TempData["RegistrationNotice"] =
                    "Votre demande a été envoyée. Un modérateur doit approuver votre compte avant votre première connexion.";
                return RedirectToAction(nameof(Login));
            default:
                throw new InvalidOperationException("Résultat d’inscription inconnu.");
        }
    }
}
