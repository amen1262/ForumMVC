namespace ForumMVC.Models;

public abstract class Message
{
    public const int LongueurMaxContenu = 5000;

    public int Id { get; set; }

    public required string Contenu { get; set; }

    public DateTime DateCreation { get; set; } = DateTime.UtcNow;

    public DateTime? DateModification { get; private set; }

    public required Utilisateur Auteur { get; set; }

    public bool Supprime { get; private set; }

    public void Modifier(string nouveauContenu)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(nouveauContenu);

        Contenu = nouveauContenu;
        DateModification = DateTime.UtcNow;
    }

    public void SupprimerLogiquement()
    {
        Supprime = true;
    }
}
