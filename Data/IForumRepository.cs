using ForumMVC.Models;

namespace ForumMVC.Data;

public interface IForumRepository
{
    IReadOnlyList<Categorie> GetCategories();

    Categorie? GetCategorieById(int categoryId);

    Categorie AddCategorie(string nom, string? description, int ordreAffichage);

    bool UpdateCategorie(int categoryId, string nom, string? description, int ordreAffichage);

    bool DeleteCategorie(int categoryId);

    IReadOnlyList<Forum> GetForums();

    Forum? GetForumById(int forumId);

    Forum? AddForum(int categoryId, string titre, string? description);

    bool UpdateForum(int forumId, int categoryId, string titre, string? description);

    bool DeleteForum(int forumId);

    IReadOnlyList<Sujet> GetDiscussions();

    IReadOnlyList<Sujet> GetDiscussionsByForumId(int forumId);

    Sujet? GetDiscussionById(int discussionId);

    IReadOnlyList<Reponse> GetReponses();

    IReadOnlyList<Reponse> GetReponsesByDiscussionId(int discussionId);

    Reponse? AddReponse(int discussionId, Utilisateur auteur, string contenu);

    Sujet? AddDiscussion(int forumId, Utilisateur auteur, string titre, string contenu);

    Message? GetMessageById(int messageId);

    bool UpdateMessage(int messageId, string contenu);

    bool DeleteMessage(int messageId);

    bool SubscribeToDiscussion(int userId, int discussionId);

    bool UnsubscribeFromDiscussion(int userId, int discussionId);

    bool IsSubscribed(int userId, int discussionId);

    IReadOnlyList<int> GetSubscribedDiscussionIds(int userId);

    IReadOnlyList<MessageNonLu> GetUnreadMessagesForUser(int userId);

    int GetUnreadCountForUser(int userId);

    bool MarkMessageAsRead(int userId, int messageId);
}
