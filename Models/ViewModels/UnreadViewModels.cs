namespace ForumMVC.Models.ViewModels;

public sealed record UnreadPageViewModel(
    IReadOnlyList<UnreadMessageViewModel> Messages);

public sealed record UnreadMessageViewModel(
    int MessageId,
    int DiscussionId,
    string DiscussionTitle,
    string ForumTitle,
    string Author,
    string Content,
    DateTime CreatedAt);
