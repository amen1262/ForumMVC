namespace ForumMVC.Models;

public class Sujet : Message
{
    public required string Titre { get; set; }

    public List<string> MotsCles { get; } = [];

    public int ForumId { get; set; }

    public required Forum Forum { get; set; }
}
