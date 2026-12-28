namespace ForumMVC.Data;

public enum AccountManagementResult
{
    Updated,
    NotFound,
    InvalidRole,
    InvalidStatus,
    SelfManagementNotAllowed,
    LastModerator
}

public enum PasswordChangeResult
{
    Updated,
    AccountNotFound,
    InvalidCurrentPassword
}
