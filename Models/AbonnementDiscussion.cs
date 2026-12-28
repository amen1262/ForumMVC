namespace ForumMVC.Models;

public sealed record AbonnementDiscussion(
    int UtilisateurId,
    int DiscussionId,
    DateTime DateAbonnement);
