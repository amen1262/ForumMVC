namespace ForumMVC.Models;

public class Abonnement
{
    public required Utilisateur Utilisateur { get; set; }

    public required Sujet Sujet { get; set; }

    public DateTime DateAbonnement { get; set; } = DateTime.UtcNow;
}
