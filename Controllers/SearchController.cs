using ForumMVC.Data;
using ForumMVC.Models;
using ForumMVC.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using System.Globalization;

namespace ForumMVC.Controllers;

public class SearchController : Controller
{
    private static readonly CompareInfo FrenchCompareInfo =
        CultureInfo.GetCultureInfo("fr-FR").CompareInfo;

    private readonly IForumRepository _forumRepository;

    public SearchController(IForumRepository forumRepository)
    {
        _forumRepository = forumRepository;
    }

    [HttpGet]
    public IActionResult Index(string? query)
    {
        var viewModel = new SearchViewModel
        {
            Query = query?.Trim() ?? string.Empty
        };

        if (!TryValidateModel(viewModel) || string.IsNullOrWhiteSpace(viewModel.Query))
        {
            return View(viewModel);
        }

        var repliesByDiscussion = _forumRepository.GetReponses()
            .GroupBy(reply => reply.Sujet.Id)
            .ToDictionary(group => group.Key, group => group.ToArray());
        var results = new List<DiscussionSummaryViewModel>();

        foreach (var discussion in _forumRepository.GetDiscussions())
        {
            var replies = repliesByDiscussion.TryGetValue(discussion.Id, out var discussionReplies)
                ? discussionReplies
                : Array.Empty<Reponse>();

            if (Matches(discussion, replies, viewModel.Query))
            {
                results.Add(ForumPageViewModelMapper.ToDiscussionSummary(discussion, replies));
            }
        }

        viewModel.Results = results
            .OrderByDescending(result => result.LastActivity)
            .ToArray();

        return View(viewModel);
    }

    private static bool Matches(Sujet discussion, IReadOnlyList<Reponse> replies, string query)
    {
        return ContainsQuery(discussion.Titre, query) ||
               ContainsQuery(discussion.Contenu, query) ||
               discussion.MotsCles.Any(keyword => ContainsQuery(keyword, query)) ||
               replies.Any(reply => ContainsQuery(reply.Contenu, query));
    }

    private static bool ContainsQuery(string value, string query)
    {
        return FrenchCompareInfo.IndexOf(
            value,
            query,
            CompareOptions.IgnoreCase | CompareOptions.IgnoreNonSpace) >= 0;
    }
}
