namespace ForumMVC.Models;

public class Utilisateur
{
    public int Id { get; set; }

    public required string Pseudonyme { get; set; }

    public required string Email { get; set; }

    public required string MotDePasseHash { get; set; }

    public string? CheminAvatar { get; set; }

    public string? Signature { get; set; }

    public List<Categorie> DomainesInteret { get; } = [];

    public DateTime DateInscription { get; set; } = DateTime.UtcNow;

    public DateTime? DateValidation { get; set; }

    public StatutCompte Statut { get; set; } = StatutCompte.EnAttente;

    public RoleUtilisateur Role { get; set; } = RoleUtilisateur.Membre;
}
