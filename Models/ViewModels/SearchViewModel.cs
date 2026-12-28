using System.ComponentModel.DataAnnotations;

namespace ForumMVC.Models.ViewModels;

public sealed class SearchViewModel
{
    [StringLength(100, ErrorMessage = "La recherche ne peut pas dépasser 100 caractères.")]
    public string Query { get; set; } = string.Empty;

    public IReadOnlyList<DiscussionSummaryViewModel> Results { get; set; } = [];
}
