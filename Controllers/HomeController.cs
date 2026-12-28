using System.Diagnostics;
using ForumMVC.Data;
using Microsoft.AspNetCore.Mvc;
using ForumMVC.Models;
using ForumMVC.Models.ViewModels;

namespace ForumMVC.Controllers;

public class HomeController : Controller
{
    private readonly IForumRepository _forumRepository;

    public HomeController(IForumRepository forumRepository)
    {
        _forumRepository = forumRepository;
    }

    public IActionResult Index()
    {
        var forums = _forumRepository.GetForums();
        var replies = _forumRepository.GetReponses();
        var categories = _forumRepository.GetCategories()
            .Select(category => new CategorySummaryViewModel(
                category.Id,
                category.Nom,
                category.Description,
                forums
                    .Where(forum => forum.Categorie.Id == category.Id)
                    .Select(forum => ForumPageViewModelMapper.ToForumSummary(
                        forum,
                        _forumRepository.GetDiscussionsByForumId(forum.Id),
                        replies))
                    .ToArray()))
            .ToArray();

        var recentDiscussions = _forumRepository.GetDiscussions()
            .Select(discussion => ForumPageViewModelMapper.ToDiscussionSummary(
                discussion,
                _forumRepository.GetReponsesByDiscussionId(discussion.Id)))
            .OrderByDescending(discussion => discussion.LastActivity)
            .Take(3)
            .ToArray();

        return View(new ForumHomeViewModel(categories, recentDiscussions));
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
