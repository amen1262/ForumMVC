using ForumMVC.Data;
using ForumMVC.Infrastructure;
using ForumMVC.Models;
using ForumMVC.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ForumMVC.Controllers;

[Authorize(Roles = nameof(RoleUtilisateur.Moderateur))]
public class AdminController : Controller
{
    private readonly InMemoryAccountStore _accountStore;
    private readonly IForumRepository _forumRepository;

    public AdminController(
        InMemoryAccountStore accountStore,
        IForumRepository forumRepository)
    {
        _accountStore = accountStore;
        _forumRepository = forumRepository;
    }

    public IActionResult Index()
    {
        return View(BuildViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Approve(int id)
    {
        if (!_accountStore.ApprovePendingAccount(id))
        {
            return NotFound();
        }

        TempData["ModerationMessage"] = "Le compte a été approuvé.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Reject(int id)
    {
        if (!_accountStore.RejectPendingAccount(id))
        {
            return NotFound();
        }

        TempData["ModerationMessage"] = "La demande d’inscription a été refusée.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult ChangeRole(int id, RoleUtilisateur role)
    {
        if (!ModelState.IsValid)
        {
            TempData["ModerationError"] = "Le rôle sélectionné est invalide.";
            return RedirectToAction(nameof(Index));
        }

        var moderatorId = GetCurrentUserId();
        if (moderatorId is null)
        {
            return Forbid();
        }

        var result = _accountStore.ChangeRole(id, role, moderatorId.Value);
        return HandleAccountManagementResult(result, "Le rôle du compte a été mis à jour.");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult SuspendAccount(int id)
    {
        var moderatorId = GetCurrentUserId();
        if (moderatorId is null)
        {
            return Forbid();
        }

        var result = _accountStore.SuspendAccount(id, moderatorId.Value);
        return HandleAccountManagementResult(result, "Le compte a été suspendu.");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult ReactivateAccount(int id)
    {
        var result = _accountStore.ReactivateAccount(id);
        return HandleAccountManagementResult(result, "Le compte a été réactivé.");
    }

    [HttpGet]
    public IActionResult CreateCategory()
    {
        return View("CategoryForm", new CategoryFormViewModel
        {
            OrdreAffichage = _forumRepository.GetCategories().Count + 1
        });
    }

    [HttpGet]
    public IActionResult EditCategory(int id)
    {
        var category = _forumRepository.GetCategorieById(id);
        if (category is null)
        {
            return NotFound();
        }

        return View("CategoryForm", new CategoryFormViewModel
        {
            Id = category.Id,
            Nom = category.Nom,
            Description = category.Description,
            OrdreAffichage = category.OrdreAffichage
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult SaveCategory(CategoryFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View("CategoryForm", model);
        }

        if (model.Id is null)
        {
            _forumRepository.AddCategorie(model.Nom, model.Description, model.OrdreAffichage);
            TempData["ModerationMessage"] = "La catégorie a été créée.";
        }
        else if (!_forumRepository.UpdateCategorie(
                     model.Id.Value,
                     model.Nom,
                     model.Description,
                     model.OrdreAffichage))
        {
            return NotFound();
        }
        else
        {
            TempData["ModerationMessage"] = "La catégorie a été modifiée.";
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult DeleteCategory(int id)
    {
        if (!_forumRepository.DeleteCategorie(id))
        {
            if (_forumRepository.GetCategorieById(id) is null)
            {
                return NotFound();
            }

            TempData["ModerationError"] =
                "La catégorie contient des sujets actifs. Supprimez ou archivez-les avant de la retirer.";
            return RedirectToAction(nameof(Index));
        }

        TempData["ModerationMessage"] = "La catégorie et ses forums vides ont été supprimés.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public IActionResult CreateForum()
    {
        var categories = _forumRepository.GetCategories();
        if (categories.Count == 0)
        {
            TempData["ModerationError"] = "Créez d’abord une catégorie.";
            return RedirectToAction(nameof(Index));
        }

        SetCategoryOptions();
        return View("ForumForm", new ForumFormViewModel
        {
            CategorieId = categories[0].Id
        });
    }

    [HttpGet]
    public IActionResult EditForum(int id)
    {
        var forum = _forumRepository.GetForumById(id);
        if (forum is null)
        {
            return NotFound();
        }

        SetCategoryOptions();
        return View("ForumForm", new ForumFormViewModel
        {
            Id = forum.Id,
            CategorieId = forum.Categorie.Id,
            Titre = forum.Titre,
            Description = forum.Description
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult SaveForum(ForumFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            SetCategoryOptions();
            return View("ForumForm", model);
        }

        if (model.Id is null)
        {
            if (_forumRepository.AddForum(model.CategorieId, model.Titre, model.Description) is null)
            {
                ModelState.AddModelError(nameof(model.CategorieId), "Sélectionnez une catégorie existante.");
                SetCategoryOptions();
                return View("ForumForm", model);
            }

            TempData["ModerationMessage"] = "Le forum a été créé.";
        }
        else if (!_forumRepository.UpdateForum(
                     model.Id.Value,
                     model.CategorieId,
                     model.Titre,
                     model.Description))
        {
            if (_forumRepository.GetForumById(model.Id.Value) is null)
            {
                return NotFound();
            }

            ModelState.AddModelError(nameof(model.CategorieId), "Sélectionnez une catégorie existante.");
            SetCategoryOptions();
            return View("ForumForm", model);
        }
        else
        {
            TempData["ModerationMessage"] = "Le forum a été modifié.";
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult DeleteForum(int id)
    {
        if (!_forumRepository.DeleteForum(id))
        {
            if (_forumRepository.GetForumById(id) is null)
            {
                return NotFound();
            }

            TempData["ModerationError"] =
                "Le forum contient des sujets actifs et ne peut pas être supprimé.";
            return RedirectToAction(nameof(Index));
        }

        TempData["ModerationMessage"] = "Le forum vide a été supprimé.";
        return RedirectToAction(nameof(Index));
    }

    private AdminViewModel BuildViewModel()
    {
        return new AdminViewModel(
            _accountStore.GetPendingAccounts()
                .Select(account => new PendingAccountViewModel(
                    account.Id,
                    account.Pseudonyme,
                    account.Email,
                    account.DateInscription))
                .ToArray(),
            _accountStore.GetAllAccounts()
                .Where(account => account.Statut != StatutCompte.EnAttente)
                .Select(account => new ManagedAccountViewModel(
                    account.Id,
                    account.Pseudonyme,
                    account.Email,
                    account.Role,
                    account.Statut))
                .ToArray(),
            _forumRepository.GetCategories()
                .Select(category => new ManagedCategoryViewModel(
                    category.Id,
                    category.Nom,
                    category.Description,
                    category.OrdreAffichage))
                .ToArray(),
            _forumRepository.GetForums()
                .Select(forum => new ManagedForumViewModel(
                    forum.Id,
                    forum.Titre,
                    forum.Description,
                    forum.Categorie.Id,
                    forum.Categorie.Nom))
                .ToArray());
    }

    private void SetCategoryOptions()
    {
        ViewData["Categories"] = _forumRepository.GetCategories()
            .Select(category => new SelectListItem(category.Nom, category.Id.ToString()))
            .ToArray();
    }

    private int? GetCurrentUserId()
    {
        return User.GetUserId();
    }

    private IActionResult HandleAccountManagementResult(
        AccountManagementResult result,
        string successMessage)
    {
        switch (result)
        {
            case AccountManagementResult.Updated:
                TempData["ModerationMessage"] = successMessage;
                break;
            case AccountManagementResult.NotFound:
                return NotFound();
            case AccountManagementResult.InvalidRole:
                TempData["ModerationError"] = "Le rôle sélectionné est invalide.";
                break;
            case AccountManagementResult.InvalidStatus:
                TempData["ModerationError"] = "Cette action n’est pas valide pour le statut du compte.";
                break;
            case AccountManagementResult.SelfManagementNotAllowed:
                TempData["ModerationError"] = "Vous ne pouvez pas modifier votre propre compte depuis cette page.";
                break;
            case AccountManagementResult.LastModerator:
                TempData["ModerationError"] = "Au moins un modérateur actif doit rester.";
                break;
        }

        return RedirectToAction(nameof(Index));
    }
}
