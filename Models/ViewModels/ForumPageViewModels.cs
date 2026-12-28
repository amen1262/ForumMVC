namespace ForumMVC.Models.ViewModels;

public sealed record ForumHomeViewModel(
    IReadOnlyList<CategorySummaryViewModel> Categories,
    IReadOnlyList<DiscussionSummaryViewModel> RecentDiscussions);

public sealed record CategorySummaryViewModel(
    int Id,
    string Name,
    string? Description,
    IReadOnlyList<ForumSummaryViewModel> Forums);

public sealed record ForumDirectoryViewModel(
    IReadOnlyList<CategoryFilterViewModel> Categories,
    IReadOnlyList<ForumSummaryViewModel> Forums);

public sealed record CategoryFilterViewModel(int Id, string Name, string Key);

public sealed record ForumSummaryViewModel(
    int Id,
    string Title,
    string? Description,
    string CategoryName,
    string CategoryKey,
    int TopicCount,
    int MessageCount,
    DateTime? LastActivity);

public sealed record DiscussionListViewModel(
    int? ForumId,
    string ForumTitle,
    string CategoryName,
    IReadOnlyList<DiscussionSummaryViewModel> Discussions);

public sealed record DiscussionSummaryViewModel(
    int Id,
    int ForumId,
    string ForumTitle,
    string CategoryName,
    string Title,
    string Author,
    int AuthorId,
    RoleUtilisateur AuthorRole,
    DateTime CreatedAt,
    DateTime? DateModified,
    int ReplyCount,
    DateTime LastActivity,
    string LastAuthor,
    IReadOnlyList<string> Keywords);

public sealed record DiscussionDetailViewModel(
    DiscussionSummaryViewModel Discussion,
    string Content,
    IReadOnlyList<DiscussionMessageViewModel> Replies,
    ReplyCreateViewModel ReplyForm,
    bool IsSubscribed);

public sealed record DiscussionMessageViewModel(
    int MessageId,
    string Author,
    int AuthorId,
    RoleUtilisateur AuthorRole,
    string Content,
    DateTime CreatedAt,
    DateTime? DateModified);
