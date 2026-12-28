namespace ForumMVC.Models;

public class SuiviMessage
{
    public required Utilisateur Utilisateur { get; set; }

    public required Message Message { get; set; }

    public bool EstLu { get; private set; }

    public DateTime? DateLecture { get; private set; }

    public void MarquerCommeLu()
    {
        if (EstLu)
        {
            return;
        }

        EstLu = true;
        DateLecture = DateTime.UtcNow;
    }
}
