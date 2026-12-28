namespace ForumMVC.Models;

public class Categorie
{
    public int Id { get; set; }

    public required string Nom { get; set; }

    public string? Description { get; set; }

    public int OrdreAffichage { get; set; }
}
