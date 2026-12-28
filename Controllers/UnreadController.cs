using ForumMVC.Data;
using ForumMVC.Infrastructure;
using ForumMVC.Models;
using ForumMVC.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ForumMVC.Controllers;

[Authorize]
public class UnreadController : Controller
{
    private readonly IForumRepository _forumRepository;
    private readonly InMemoryAccountStore _accountStore;

    public UnreadController(
        IForumRepository forumRepository,
        InMemoryAccountStore accountStore)
    {
        _forumRepository = forumRepository;
        _accountStore = accountStore;
    }

    public IActionResult Index()
    {
        var userId = GetActiveUserId();
        if (userId is null)
        {
            return Forbid();
        }

        var messages = _forumRepository.GetUnreadMessagesForUser(userId.Value)
            .Select(unread => new UnreadMessageViewModel(
                unread.Message.Id,
                unread.Discussion.Id,
                unread.Discussion.Titre,
                unread.Discussion.Forum.Titre,
                unread.Message.Auteur.Pseudonyme,
                unread.Message.Contenu,
                unread.Message.DateCreation))
            .ToArray();

        return View(new UnreadPageViewModel(messages));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult MarkAsRead(int id)
    {
        var userId = GetActiveUserId();
        if (userId is null)
        {
            return Forbid();
        }

        if (!_forumRepository.MarkMessageAsRead(userId.Value, id))
        {
            return NotFound();
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult MarkSelected(int[] messageIds)
    {
        var userId = GetActiveUserId();
        if (userId is null)
        {
            return Forbid();
        }

        var unreadMessageIds = _forumRepository.GetUnreadMessagesForUser(userId.Value)
            .Select(unread => unread.Message.Id)
            .ToHashSet();
        var markedCount = 0;
        foreach (var messageId in messageIds.Distinct().Where(unreadMessageIds.Contains))
        {
            if (_forumRepository.MarkMessageAsRead(userId.Value, messageId))
            {
                markedCount++;
            }
        }

        TempData["UnreadMessage"] = markedCount > 0
            ? $"{markedCount} message(s) sélectionné(s) marqué(s) comme lu(s)."
            : "Aucun message non lu valide n’a été sélectionné.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult MarkAllRead()
    {
        var userId = GetActiveUserId();
        if (userId is null)
        {
            return Forbid();
        }

        var unreadMessages = _forumRepository.GetUnreadMessagesForUser(userId.Value);
        var markedCount = 0;
        foreach (var unread in unreadMessages)
        {
            if (_forumRepository.MarkMessageAsRead(userId.Value, unread.Message.Id))
            {
                markedCount++;
            }
        }

        TempData["UnreadMessage"] = markedCount > 0
            ? "Tous les messages non lus ont été marqués comme lus."
            : "Aucun message non lu à marquer.";
        return RedirectToAction(nameof(Index));
    }

    private int? GetActiveUserId()
    {
        var userId = User.GetUserId();
        if (userId is null)
        {
            return null;
        }

        return _accountStore.FindById(userId.Value)?.Statut == StatutCompte.Actif
            ? userId
            : null;
    }
}
