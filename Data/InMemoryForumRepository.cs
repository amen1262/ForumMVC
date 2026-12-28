using ForumMVC.Models;

namespace ForumMVC.Data;

public sealed class InMemoryForumRepository : IForumRepository
{
    private readonly object _sync = new();
    private readonly List<Categorie> _categories;
    private readonly List<Forum> _forums;
    private readonly List<Sujet> _discussions;
    private readonly List<Reponse> _reponses;
    private readonly List<AbonnementDiscussion> _abonnements = [];
    private readonly HashSet<(int UserId, int MessageId)> _messagesLus = [];

    public InMemoryForumRepository(InMemoryAccountStore accountStore)
    {
        ArgumentNullException.ThrowIfNull(accountStore);

        var seed = StaticForumData.CreateSeed(accountStore.GetAllActiveAccounts());
        _categories = seed.Categories.ToList();
        _forums = seed.Forums.ToList();
        _discussions = seed.Discussions.ToList();
        _reponses = seed.Reponses.ToList();
    }

    public IReadOnlyList<Categorie> GetCategories()
    {
        lock (_sync)
        {
            return _categories
                .OrderBy(category => category.OrdreAffichage)
                .ToArray();
        }
    }

    public Categorie? GetCategorieById(int categoryId)
    {
        lock (_sync)
        {
            return _categories.FirstOrDefault(category => category.Id == categoryId);
        }
    }

    public Categorie AddCategorie(string nom, string? description, int ordreAffichage)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(nom);

        lock (_sync)
        {
            var category = new Categorie
            {
                Id = _categories.Select(item => item.Id).DefaultIfEmpty(0).Max() + 1,
                Nom = nom.Trim(),
                Description = string.IsNullOrWhiteSpace(description) ? null : description.Trim(),
                OrdreAffichage = ordreAffichage
            };

            _categories.Add(category);
            return category;
        }
    }

    public bool UpdateCategorie(int categoryId, string nom, string? description, int ordreAffichage)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(nom);

        lock (_sync)
        {
            var category = _categories.FirstOrDefault(item => item.Id == categoryId);
            if (category is null)
            {
                return false;
            }

            category.Nom = nom.Trim();
            category.Description = string.IsNullOrWhiteSpace(description) ? null : description.Trim();
            category.OrdreAffichage = ordreAffichage;
            return true;
        }
    }

    public bool DeleteCategorie(int categoryId)
    {
        lock (_sync)
        {
            var category = _categories.FirstOrDefault(item => item.Id == categoryId);
            if (category is null)
            {
                return false;
            }

            var categoryForums = _forums
                .Where(forum => forum.Categorie.Id == categoryId)
                .ToArray();
            if (categoryForums.Any(forum =>
                    _discussions.Any(discussion =>
                        discussion.Forum.Id == forum.Id && !discussion.Supprime)))
            {
                return false;
            }

            var forumIds = categoryForums.Select(forum => forum.Id).ToHashSet();
            var removedDiscussionIds = _discussions
                .Where(discussion => forumIds.Contains(discussion.Forum.Id))
                .Select(discussion => discussion.Id)
                .ToHashSet();

            _forums.RemoveAll(forum => forumIds.Contains(forum.Id));
            _categories.Remove(category);
            RemoveTrackingForDiscussions(removedDiscussionIds);
            return true;
        }
    }

    public IReadOnlyList<Forum> GetForums()
    {
        lock (_sync)
        {
            return _forums
                .OrderBy(forum => forum.Id)
                .ToArray();
        }
    }

    public Forum? AddForum(int categoryId, string titre, string? description)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(titre);

        lock (_sync)
        {
            var category = _categories.FirstOrDefault(item => item.Id == categoryId);
            if (category is null)
            {
                return null;
            }

            var forum = new Forum
            {
                Id = _forums.Select(item => item.Id).DefaultIfEmpty(0).Max() + 1,
                Titre = titre.Trim(),
                Description = string.IsNullOrWhiteSpace(description) ? null : description.Trim(),
                Categorie = category
            };

            _forums.Add(forum);
            return forum;
        }
    }

    public bool UpdateForum(int forumId, int categoryId, string titre, string? description)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(titre);

        lock (_sync)
        {
            var forum = _forums.FirstOrDefault(item => item.Id == forumId);
            var category = _categories.FirstOrDefault(item => item.Id == categoryId);
            if (forum is null || category is null)
            {
                return false;
            }

            forum.Titre = titre.Trim();
            forum.Description = string.IsNullOrWhiteSpace(description) ? null : description.Trim();
            forum.Categorie = category;
            return true;
        }
    }

    public bool DeleteForum(int forumId)
    {
        lock (_sync)
        {
            var forum = _forums.FirstOrDefault(item => item.Id == forumId);
            if (forum is null || _discussions.Any(discussion =>
                    discussion.Forum.Id == forumId && !discussion.Supprime))
            {
                return false;
            }

            var removedDiscussionIds = _discussions
                .Where(discussion => discussion.Forum.Id == forumId)
                .Select(discussion => discussion.Id)
                .ToHashSet();
            _forums.Remove(forum);
            RemoveTrackingForDiscussions(removedDiscussionIds);
            return true;
        }
    }

    public Forum? GetForumById(int forumId)
    {
        lock (_sync)
        {
            return _forums.FirstOrDefault(forum => forum.Id == forumId);
        }
    }

    public IReadOnlyList<Sujet> GetDiscussions()
    {
        lock (_sync)
        {
            return _discussions
                .Where(discussion => !discussion.Supprime)
                .ToArray();
        }
    }

    public IReadOnlyList<Sujet> GetDiscussionsByForumId(int forumId)
    {
        lock (_sync)
        {
            return _discussions
                .Where(topic => topic.Forum.Id == forumId && !topic.Supprime)
                .ToArray();
        }
    }

    public Sujet? GetDiscussionById(int discussionId)
    {
        lock (_sync)
        {
            return _discussions.FirstOrDefault(topic =>
                topic.Id == discussionId && !topic.Supprime);
        }
    }

    public IReadOnlyList<Reponse> GetReponses()
    {
        lock (_sync)
        {
            return _reponses
                .Where(reply => !reply.Supprime)
                .ToArray();
        }
    }

    public IReadOnlyList<Reponse> GetReponsesByDiscussionId(int discussionId)
    {
        lock (_sync)
        {
            return _reponses
                .Where(reply => reply.Sujet.Id == discussionId)
                .Where(reply => !reply.Supprime)
                .OrderBy(reply => reply.DateCreation)
                .ToArray();
        }
    }

    public Reponse? AddReponse(int discussionId, Utilisateur auteur, string contenu)
    {
        ArgumentNullException.ThrowIfNull(auteur);
        ArgumentException.ThrowIfNullOrWhiteSpace(contenu);

        lock (_sync)
        {
            var discussion = _discussions.FirstOrDefault(topic => topic.Id == discussionId);
            if (discussion is null)
            {
                return null;
            }

            var reponse = new Reponse
            {
                Id = GetNextMessageId(),
                Contenu = contenu.Trim(),
                DateCreation = DateTime.UtcNow,
                Auteur = auteur,
                Sujet = discussion,
                MessageParent = discussion
            };

            _reponses.Add(reponse);
            return reponse;
        }
    }

    public Sujet? AddDiscussion(int forumId, Utilisateur auteur, string titre, string contenu)
    {
        ArgumentNullException.ThrowIfNull(auteur);
        ArgumentException.ThrowIfNullOrWhiteSpace(titre);
        ArgumentException.ThrowIfNullOrWhiteSpace(contenu);

        lock (_sync)
        {
            var forum = _forums.FirstOrDefault(item => item.Id == forumId);
            if (forum is null)
            {
                return null;
            }

            var discussion = new Sujet
            {
                Id = GetNextMessageId(),
                Titre = titre.Trim(),
                Contenu = contenu.Trim(),
                DateCreation = DateTime.UtcNow,
                Auteur = auteur,
                ForumId = forum.Id,
                Forum = forum
            };

            _discussions.Add(discussion);
            _abonnements.Add(new AbonnementDiscussion(
                auteur.Id,
                discussion.Id,
                discussion.DateCreation));
            return discussion;
        }
    }

    public Message? GetMessageById(int messageId)
    {
        lock (_sync)
        {
            return FindActiveMessageById(messageId);
        }
    }

    public bool UpdateMessage(int messageId, string contenu)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(contenu);

        lock (_sync)
        {
            var message = FindActiveMessageById(messageId);
            if (message is null)
            {
                return false;
            }

            message.Modifier(contenu.Trim());
            return true;
        }
    }

    public bool DeleteMessage(int messageId)
    {
        lock (_sync)
        {
            var message = FindActiveMessageById(messageId);
            if (message is null)
            {
                return false;
            }

            message.SupprimerLogiquement();
            if (message is Sujet discussion)
            {
                foreach (var reply in _reponses.Where(reply => reply.Sujet.Id == discussion.Id))
                {
                    reply.SupprimerLogiquement();
                }

                RemoveTrackingForDiscussions(new HashSet<int> { discussion.Id });
            }
            else
            {
                _messagesLus.RemoveWhere(entry => entry.MessageId == messageId);
            }

            return true;
        }
    }

    public bool SubscribeToDiscussion(int userId, int discussionId)
    {
        lock (_sync)
        {
            if (FindActiveDiscussionById(discussionId) is null)
            {
                return false;
            }

            if (_abonnements.All(subscription =>
                    subscription.UtilisateurId != userId ||
                    subscription.DiscussionId != discussionId))
            {
                _abonnements.Add(new AbonnementDiscussion(
                    userId,
                    discussionId,
                    DateTime.UtcNow));
            }

            return true;
        }
    }

    public bool UnsubscribeFromDiscussion(int userId, int discussionId)
    {
        lock (_sync)
        {
            if (FindActiveDiscussionById(discussionId) is null)
            {
                return false;
            }

            _abonnements.RemoveAll(subscription =>
                subscription.UtilisateurId == userId &&
                subscription.DiscussionId == discussionId);
            return true;
        }
    }

    public bool IsSubscribed(int userId, int discussionId)
    {
        lock (_sync)
        {
            return _abonnements.Any(subscription =>
                subscription.UtilisateurId == userId &&
                subscription.DiscussionId == discussionId);
        }
    }

    public IReadOnlyList<int> GetSubscribedDiscussionIds(int userId)
    {
        lock (_sync)
        {
            return _abonnements
                .Where(subscription => subscription.UtilisateurId == userId)
                .Select(subscription => subscription.DiscussionId)
                .ToArray();
        }
    }

    public IReadOnlyList<MessageNonLu> GetUnreadMessagesForUser(int userId)
    {
        lock (_sync)
        {
            var unreadMessages = new List<MessageNonLu>();
            foreach (var subscription in _abonnements.Where(item => item.UtilisateurId == userId))
            {
                var discussion = FindActiveDiscussionById(subscription.DiscussionId);
                if (discussion is null)
                {
                    continue;
                }

                AddUnreadMessageIfEligible(
                    unreadMessages,
                    discussion,
                    discussion,
                    subscription,
                    userId);

                foreach (var reply in _reponses.Where(reply =>
                             reply.Sujet.Id == discussion.Id && !reply.Supprime))
                {
                    AddUnreadMessageIfEligible(
                        unreadMessages,
                        discussion,
                        reply,
                        subscription,
                        userId);
                }
            }

            return unreadMessages
                .OrderByDescending(item => item.Message.DateCreation)
                .ToArray();
        }
    }

    public int GetUnreadCountForUser(int userId)
    {
        return GetUnreadMessagesForUser(userId).Count;
    }

    public bool MarkMessageAsRead(int userId, int messageId)
    {
        lock (_sync)
        {
            var message = FindActiveMessageById(messageId);
            if (message is null || message.Auteur.Id == userId)
            {
                return false;
            }

            var discussion = message is Sujet topic ? topic : ((Reponse)message).Sujet;
            var subscription = _abonnements.FirstOrDefault(item =>
                item.UtilisateurId == userId && item.DiscussionId == discussion.Id);
            if (subscription is null || message.DateCreation <= subscription.DateAbonnement)
            {
                return false;
            }

            _messagesLus.Add((userId, messageId));
            return true;
        }
    }

    private int GetNextMessageId()
    {
        return _discussions
            .Select(discussion => discussion.Id)
            .Concat(_reponses.Select(reponse => reponse.Id))
            .DefaultIfEmpty(0)
            .Max() + 1;
    }

    private Message? FindActiveMessageById(int messageId)
    {
        return (Message?)_discussions
                   .FirstOrDefault(discussion => discussion.Id == messageId && !discussion.Supprime)
               ?? _reponses.FirstOrDefault(reply => reply.Id == messageId && !reply.Supprime);
    }

    private Sujet? FindActiveDiscussionById(int discussionId)
    {
        return _discussions.FirstOrDefault(discussion =>
            discussion.Id == discussionId && !discussion.Supprime);
    }

    private void AddUnreadMessageIfEligible(
        ICollection<MessageNonLu> unreadMessages,
        Sujet discussion,
        Message message,
        AbonnementDiscussion subscription,
        int userId)
    {
        if (message.DateCreation > subscription.DateAbonnement &&
            message.Auteur.Id != userId &&
            !_messagesLus.Contains((userId, message.Id)))
        {
            unreadMessages.Add(new MessageNonLu(discussion, message));
        }
    }

    private void RemoveTrackingForDiscussions(IReadOnlySet<int> discussionIds)
    {
        _abonnements.RemoveAll(subscription => discussionIds.Contains(subscription.DiscussionId));

        var messageIds = _discussions
            .Where(discussion => discussionIds.Contains(discussion.Id))
            .Select(discussion => discussion.Id)
            .Concat(_reponses
                .Where(reply => discussionIds.Contains(reply.Sujet.Id))
                .Select(reply => reply.Id))
            .ToHashSet();
        _messagesLus.RemoveWhere(entry => messageIds.Contains(entry.MessageId));
    }
}
