using ForumMVC.Data;
using ForumMVC.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace ForumMVC.Controllers;

public class ForumsController : Controller
{
    private readonly IForumRepository _forumRepository;

    public ForumsController(IForumRepository forumRepository)
    {
        _forumRepository = forumRepository;
    }

    public IActionResult Index()
    {
        var replies = _forumRepository.GetReponses();
        var viewModel = new ForumDirectoryViewModel(
            _forumRepository.GetCategories()
                .Select(category => new CategoryFilterViewModel(
                    category.Id,
                    category.Nom,
                    ForumPageViewModelMapper.GetCategoryKey(category.Id)))
                .ToArray(),
            _forumRepository.GetForums()
                .Select(forum => ForumPageViewModelMapper.ToForumSummary(
                    forum,
                    _forumRepository.GetDiscussionsByForumId(forum.Id),
                    replies))
                .ToArray());

        return View(viewModel);
    }
}
