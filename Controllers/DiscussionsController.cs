using ForumMVC.Data;
using ForumMVC.Infrastructure;
using ForumMVC.Models;
using ForumMVC.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ForumMVC.Controllers;

public class DiscussionsController : Controller
{
    private readonly IForumRepository _forumRepository;
    private readonly InMemoryAccountStore _accountStore;

    public DiscussionsController(
        IForumRepository forumRepository,
        InMemoryAccountStore accountStore)
    {
        _forumRepository = forumRepository;
        _accountStore = accountStore;
    }

    public IActionResult Index(int? forumId)
    {
        Forum? forum = null;
        IReadOnlyList<Sujet> sourceDiscussions;
        if (forumId.HasValue)
        {
            forum = _forumRepository.GetForumById(forumId.Value);
            if (forum is null)
            {
                return NotFound();
            }

            sourceDiscussions = _forumRepository.GetDiscussionsByForumId(forum.Id);
        }
        else
        {
            sourceDiscussions = _forumRepository.GetDiscussions();
        }

        var discussions = sourceDiscussions
            .Select(discussion => ForumPageViewModelMapper.ToDiscussionSummary(
                discussion,
                _forumRepository.GetReponsesByDiscussionId(discussion.Id)))
            .OrderByDescending(discussion => discussion.LastActivity)
            .ToArray();

        return View(new DiscussionListViewModel(
            forum?.Id,
            forum?.Titre ?? "Toutes les discussions",
            forum?.Categorie.Nom ?? "Tous les forums",
            discussions));
    }

    [HttpGet]
    [Authorize]
    public IActionResult Create(int forumId)
    {
        var forum = _forumRepository.GetForumById(forumId);
        if (forum is null)
        {
            return NotFound();
        }

        ViewData["ForumTitle"] = forum.Titre;
        return View(new DiscussionCreateViewModel { ForumId = forum.Id });
    }

    [HttpPost]
    [Authorize]
    [ValidateAntiForgeryToken]
    public IActionResult Create(DiscussionCreateViewModel model)
    {
        var forum = _forumRepository.GetForumById(model.ForumId);
        if (forum is null)
        {
            return NotFound();
        }

        if (string.IsNullOrWhiteSpace(model.Title))
        {
            ModelState.AddModelError(nameof(model.Title), "Le titre du sujet ne peut pas être vide.");
        }

        if (string.IsNullOrWhiteSpace(model.Content))
        {
            ModelState.AddModelError(nameof(model.Content), "Le contenu du sujet ne peut pas être vide.");
        }

        if (!ModelState.IsValid)
        {
            ViewData["ForumTitle"] = forum.Titre;
            return View(model);
        }

        var auteur = GetAuthenticatedAuthor();
        if (auteur is null)
        {
            return Forbid();
        }

        var discussion = _forumRepository.AddDiscussion(
            forum.Id,
            auteur,
            model.Title,
            model.Content);
        if (discussion is null)
        {
            return NotFound();
        }

        return RedirectToAction(nameof(Details), new { id = discussion.Id });
    }

    public IActionResult Details(int id)
    {
        var topic = _forumRepository.GetDiscussionById(id);

        if (topic is null)
        {
            return NotFound();
        }

        return View(CreateDiscussionDetailViewModel(topic));
    }

    [HttpGet]
    [Authorize]
    public IActionResult Edit(int id)
    {
        var message = _forumRepository.GetMessageById(id);
        if (message is null)
        {
            return NotFound();
        }

        var auteur = GetAuthenticatedAuthor();
        if (auteur is null)
        {
            return Forbid();
        }

        if (!CanManageMessage(message, auteur.Id))
        {
            return Forbid();
        }

        var discussion = GetDiscussionForMessage(message);
        ViewData["MessageType"] = message is Sujet ? "sujet" : "réponse";
        return View(new MessageEditViewModel
        {
            MessageId = message.Id,
            DiscussionId = discussion.Id,
            Content = message.Contenu
        });
    }

    [HttpPost]
    [Authorize]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(MessageEditViewModel model)
    {
        var message = _forumRepository.GetMessageById(model.MessageId);
        if (message is null)
        {
            return NotFound();
        }

        var auteur = GetAuthenticatedAuthor();
        if (auteur is null)
        {
            return Forbid();
        }

        if (!CanManageMessage(message, auteur.Id))
        {
            return Forbid();
        }

        var discussion = GetDiscussionForMessage(message);
        ViewData["MessageType"] = message is Sujet ? "sujet" : "réponse";
        if (!ModelState.IsValid || string.IsNullOrWhiteSpace(model.Content))
        {
            if (string.IsNullOrWhiteSpace(model.Content))
            {
                ModelState.AddModelError(nameof(model.Content), "Le contenu ne peut pas être vide.");
            }

            return View(model);
        }

        if (!_forumRepository.UpdateMessage(message.Id, model.Content))
        {
            return NotFound();
        }

        TempData["DiscussionMessage"] = "Le message a été modifié.";
        return RedirectToAction(nameof(Details), new { id = discussion.Id });
    }

    [HttpPost]
    [Authorize]
    [ValidateAntiForgeryToken]
    public IActionResult Delete(int id)
    {
        var message = _forumRepository.GetMessageById(id);
        if (message is null)
        {
            return NotFound();
        }

        var auteur = GetAuthenticatedAuthor();
        if (auteur is null)
        {
            return Forbid();
        }

        if (!CanManageMessage(message, auteur.Id))
        {
            return Forbid();
        }

        var discussion = GetDiscussionForMessage(message);
        if (!_forumRepository.DeleteMessage(message.Id))
        {
            return NotFound();
        }

        TempData["DiscussionMessage"] = "Le message a été supprimé.";
        return message is Sujet
            ? RedirectToAction(nameof(Index), new { forumId = discussion.Forum.Id })
            : RedirectToAction(nameof(Details), new { id = discussion.Id });
    }

    [HttpPost]
    [Authorize]
    [ValidateAntiForgeryToken]
    public IActionResult Reply([Bind(Prefix = "ReplyForm")] ReplyCreateViewModel replyForm)
    {
        var topic = _forumRepository.GetDiscussionById(replyForm.DiscussionId);
        if (topic is null)
        {
            return NotFound();
        }

        if (string.IsNullOrWhiteSpace(replyForm.Content))
        {
            ModelState.AddModelError(
                "ReplyForm.Content",
                "Le contenu de la réponse ne peut pas être vide.");
        }

        if (!ModelState.IsValid)
        {
            return View("Details", CreateDiscussionDetailViewModel(topic, replyForm));
        }

        var auteur = GetAuthenticatedAuthor();
        if (auteur is null)
        {
            return Forbid();
        }

        var reponse = _forumRepository.AddReponse(topic.Id, auteur, replyForm.Content);
        if (reponse is null)
        {
            return NotFound();
        }

        return RedirectToAction(nameof(Details), new { id = topic.Id });
    }

    [HttpPost]
    [Authorize]
    [ValidateAntiForgeryToken]
    public IActionResult Subscribe(int id)
    {
        var auteur = GetAuthenticatedAuthor();
        if (auteur is null)
        {
            return Forbid();
        }

        if (!_forumRepository.SubscribeToDiscussion(auteur.Id, id))
        {
            return NotFound();
        }

        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost]
    [Authorize]
    [ValidateAntiForgeryToken]
    public IActionResult Unsubscribe(int id)
    {
        var auteur = GetAuthenticatedAuthor();
        if (auteur is null)
        {
            return Forbid();
        }

        if (!_forumRepository.UnsubscribeFromDiscussion(auteur.Id, id))
        {
            return NotFound();
        }

        return RedirectToAction(nameof(Details), new { id });
    }

    private DiscussionDetailViewModel CreateDiscussionDetailViewModel(
        Sujet topic,
        ReplyCreateViewModel? replyForm = null)
    {
        var topicReplies = _forumRepository.GetReponsesByDiscussionId(topic.Id);
        var replies = topicReplies
            .Select(reply => new DiscussionMessageViewModel(
                reply.Id,
                reply.Auteur.Pseudonyme,
                reply.Auteur.Id,
                reply.Auteur.Role,
                reply.Contenu,
                reply.DateCreation,
                reply.DateModification))
            .ToArray();
        var auteur = GetAuthenticatedAuthor();

        return new DiscussionDetailViewModel(
            ForumPageViewModelMapper.ToDiscussionSummary(
                topic,
                topicReplies),
            topic.Contenu,
            replies,
            replyForm ?? new ReplyCreateViewModel { DiscussionId = topic.Id },
            auteur is not null && _forumRepository.IsSubscribed(auteur.Id, topic.Id));
    }

    private bool CanManageMessage(Message message, int userId)
    {
        return User.IsInRole(nameof(RoleUtilisateur.Moderateur)) ||
               message.Auteur.Id == userId;
    }

    private static Sujet GetDiscussionForMessage(Message message)
    {
        return message is Sujet topic ? topic : ((Reponse)message).Sujet;
    }

    private Utilisateur? GetAuthenticatedAuthor()
    {
        var userId = User.GetUserId();
        if (userId is null)
        {
            return null;
        }

        var auteur = _accountStore.FindById(userId.Value);
        return auteur?.Statut == StatutCompte.Actif ? auteur : null;
    }
}
