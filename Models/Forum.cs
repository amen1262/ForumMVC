namespace ForumMVC.Models;

public class Forum
{
    public int Id { get; set; }

    public required string Titre { get; set; }

    public string? Description { get; set; }

    public DateTime DateCreation { get; set; } = DateTime.UtcNow;

    public required Categorie Categorie { get; set; }
}
