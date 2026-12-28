using ForumMVC.Data;
using ForumMVC.Infrastructure;
using ForumMVC.Models;
using ForumMVC.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ForumMVC.Controllers;

[Authorize]
public class ProfileController : Controller
{
    private readonly InMemoryAccountStore _accountStore;

    public ProfileController(InMemoryAccountStore accountStore)
    {
        _accountStore = accountStore;
    }

    public IActionResult Index()
    {
        var account = GetActiveAccount();
        return account is null
            ? Forbid()
            : View(CreatePageViewModel(account));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Update(
        [Bind(Prefix = "Profile")] ProfileUpdateViewModel model)
    {
        var account = GetActiveAccount();
        if (account is null)
        {
            return Forbid();
        }

        if (!string.IsNullOrWhiteSpace(model.AvatarUrl) &&
            (!Uri.TryCreate(model.AvatarUrl, UriKind.Absolute, out var avatarUri) ||
             avatarUri.Scheme != Uri.UriSchemeHttps))
        {
            ModelState.AddModelError(
                "Profile.AvatarUrl",
                "Utilisez une adresse d’avatar HTTPS valide.");
        }

        if (!ModelState.IsValid)
        {
            return View("Index", CreatePageViewModel(account, model));
        }

        if (!_accountStore.UpdateProfile(account.Id, model.AvatarUrl, model.Signature))
        {
            return Forbid();
        }

        TempData["ProfileMessage"] = "Votre profil a été mis à jour.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult ChangePassword(
        [Bind(Prefix = "PasswordForm")] ChangePasswordViewModel model)
    {
        var account = GetActiveAccount();
        if (account is null)
        {
            return Forbid();
        }

        if (!ModelState.IsValid)
        {
            return View("Index", CreatePageViewModel(account, passwordForm: model));
        }

        var result = _accountStore.ChangePassword(
            account.Id,
            model.CurrentPassword,
            model.NewPassword);
        if (result == PasswordChangeResult.InvalidCurrentPassword)
        {
            ModelState.AddModelError(
                "PasswordForm.CurrentPassword",
                "Le mot de passe actuel est incorrect.");
            return View("Index", CreatePageViewModel(account, passwordForm: model));
        }

        if (result != PasswordChangeResult.Updated)
        {
            return Forbid();
        }

        TempData["ProfileMessage"] = "Votre mot de passe a été modifié.";
        return RedirectToAction(nameof(Index));
    }

    private Utilisateur? GetActiveAccount()
    {
        var userId = User.GetUserId();
        if (userId is null)
        {
            return null;
        }

        var account = _accountStore.FindById(userId.Value);
        return account?.Statut == StatutCompte.Actif ? account : null;
    }

    private static ProfilePageViewModel CreatePageViewModel(
        Utilisateur account,
        ProfileUpdateViewModel? profileForm = null,
        ChangePasswordViewModel? passwordForm = null)
    {
        var profile = new ProfileViewModel(
            account.Pseudonyme,
            account.Email,
            account.DateInscription,
            profileForm?.AvatarUrl ?? account.CheminAvatar,
            profileForm?.Signature ?? account.Signature);

        return new ProfilePageViewModel(
            profile,
            passwordForm ?? new ChangePasswordViewModel());
    }
}
