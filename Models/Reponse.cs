namespace ForumMVC.Models;

public class Reponse : Message
{
    public required Sujet Sujet { get; set; }

    public Message? MessageParent { get; set; }
}
