using System.ComponentModel.DataAnnotations;

namespace ForumMVC.Models.ViewModels;

public sealed class MessageEditViewModel
{
    [Range(1, int.MaxValue)]
    public int MessageId { get; set; }

    [Range(1, int.MaxValue)]
    public int DiscussionId { get; set; }

    [Required(ErrorMessage = "Le contenu du message est obligatoire.")]
    [StringLength(Message.LongueurMaxContenu, ErrorMessage = "Le contenu ne peut pas dépasser 5000 caractères.")]
    public string Content { get; set; } = string.Empty;
}
