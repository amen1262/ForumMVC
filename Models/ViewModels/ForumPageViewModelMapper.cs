using ForumMVC.Models;
using System.Globalization;

namespace ForumMVC.Models.ViewModels;

public static class ForumPageViewModelMapper
{
    public static ForumSummaryViewModel ToForumSummary(
        Forum forum,
        IReadOnlyList<Sujet> discussions,
        IReadOnlyList<Reponse> reponses)
    {
        var discussionIds = discussions.Select(discussion => discussion.Id).ToHashSet();
        var forumReplies = reponses
            .Where(reply => discussionIds.Contains(reply.Sujet.Id))
            .ToArray();
        var lastActivity = discussions
            .Select(discussion => discussion.DateCreation)
            .Concat(forumReplies.Select(reply => reply.DateCreation))
            .OrderByDescending(date => date)
            .FirstOrDefault();

        return new ForumSummaryViewModel(
            forum.Id,
            forum.Titre,
            forum.Description,
            forum.Categorie.Nom,
            GetCategoryKey(forum.Categorie.Id),
            discussions.Count,
            discussions.Count + forumReplies.Length,
            discussions.Count == 0 ? null : lastActivity);
    }

    public static DiscussionSummaryViewModel ToDiscussionSummary(
        Sujet discussion,
        IReadOnlyList<Reponse> reponses)
    {
        var lastReply = reponses
            .OrderByDescending(reply => reply.DateCreation)
            .FirstOrDefault();

        return new DiscussionSummaryViewModel(
            discussion.Id,
            discussion.Forum.Id,
            discussion.Forum.Titre,
            discussion.Forum.Categorie.Nom,
            discussion.Titre,
            discussion.Auteur.Pseudonyme,
            discussion.Auteur.Id,
            discussion.Auteur.Role,
            discussion.DateCreation,
            discussion.DateModification,
            reponses.Count,
            lastReply?.DateCreation ?? discussion.DateCreation,
            lastReply?.Auteur.Pseudonyme ?? discussion.Auteur.Pseudonyme,
            discussion.MotsCles.ToArray());
    }

    public static string GetCategoryKey(int categoryId)
    {
        return categoryId.ToString(CultureInfo.InvariantCulture);
    }
}
