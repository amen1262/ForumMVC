using System.ComponentModel.DataAnnotations;

namespace ForumMVC.Models.ViewModels;

public sealed class ReplyCreateViewModel
{
    [Range(1, int.MaxValue)]
    public int DiscussionId { get; set; }

    [Required(ErrorMessage = "Le contenu de la réponse est obligatoire.")]
    [StringLength(Message.LongueurMaxContenu, ErrorMessage = "La réponse ne peut pas dépasser 5000 caractères.")]
    public string Content { get; set; } = string.Empty;
}
