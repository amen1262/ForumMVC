namespace ForumMVC.Models.ViewModels;

public sealed record PendingAccountViewModel(
    int Id,
    string Pseudonyme,
    string Email,
    DateTime DateInscription);

public sealed record AdminViewModel(
    IReadOnlyList<PendingAccountViewModel> PendingAccounts,
    IReadOnlyList<ManagedAccountViewModel> Accounts,
    IReadOnlyList<ManagedCategoryViewModel> Categories,
    IReadOnlyList<ManagedForumViewModel> Forums);

public sealed record ManagedAccountViewModel(
    int Id,
    string Pseudonyme,
    string Email,
    RoleUtilisateur Role,
    StatutCompte Statut);

public sealed record ManagedCategoryViewModel(
    int Id,
    string Nom,
    string? Description,
    int OrdreAffichage);

public sealed record ManagedForumViewModel(
    int Id,
    string Titre,
    string? Description,
    int CategoryId,
    string CategoryName);

public sealed class CategoryFormViewModel
{
    public int? Id { get; set; }

    [System.ComponentModel.DataAnnotations.Required(ErrorMessage = "Le nom de la catégorie est obligatoire.")]
    [System.ComponentModel.DataAnnotations.StringLength(100)]
    public string Nom { get; set; } = string.Empty;

    [System.ComponentModel.DataAnnotations.StringLength(500)]
    public string? Description { get; set; }

    [System.ComponentModel.DataAnnotations.Range(0, int.MaxValue)]
    public int OrdreAffichage { get; set; }
}

public sealed class ForumFormViewModel
{
    public int? Id { get; set; }

    [System.ComponentModel.DataAnnotations.Range(1, int.MaxValue)]
    public int CategorieId { get; set; }

    [System.ComponentModel.DataAnnotations.Required(ErrorMessage = "Le nom du forum est obligatoire.")]
    [System.ComponentModel.DataAnnotations.StringLength(100)]
    public string Titre { get; set; } = string.Empty;

    [System.ComponentModel.DataAnnotations.StringLength(500)]
    public string? Description { get; set; }
}
