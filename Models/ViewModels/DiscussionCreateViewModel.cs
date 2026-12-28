using System.ComponentModel.DataAnnotations;

namespace ForumMVC.Models.ViewModels;

public sealed class DiscussionCreateViewModel
{
    [Range(1, int.MaxValue)]
    public int ForumId { get; set; }

    [Required(ErrorMessage = "Le titre du sujet est obligatoire.")]
    [StringLength(150, ErrorMessage = "Le titre ne peut pas dépasser 150 caractères.")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Le contenu du sujet est obligatoire.")]
    [StringLength(Message.LongueurMaxContenu, ErrorMessage = "Le contenu ne peut pas dépasser 5000 caractères.")]
    public string Content { get; set; } = string.Empty;
}
