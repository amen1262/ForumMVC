using ForumMVC.Models;

namespace ForumMVC.Data;

public sealed record ForumSeedData(
    IReadOnlyList<Categorie> Categories,
    IReadOnlyList<Forum> Forums,
    IReadOnlyList<Sujet> Discussions,
    IReadOnlyList<Reponse> Reponses);
