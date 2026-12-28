using ForumMVC.Models;
using Microsoft.AspNetCore.Identity;

namespace ForumMVC.Data;

public sealed class InMemoryAccountStore
{
    private readonly object _sync = new();
    private readonly PasswordHasher<Utilisateur> _passwordHasher = new();
    private readonly List<Utilisateur> _accounts = [];

    public InMemoryAccountStore()
    {
        EnsureDemoAccount(
            1001,
            "admin",
            "admin@opentalk.local",
            "Admin123!",
            RoleUtilisateur.Moderateur);
        EnsureDemoAccount(
            1002,
            "demo",
            "demo@opentalk.local",
            "Demo123!",
            RoleUtilisateur.Membre);
    }

    public Utilisateur? Authenticate(string identifier, string password)
    {
        var normalizedIdentifier = identifier.Trim();
        lock (_sync)
        {
            var account = _accounts.FirstOrDefault(user =>
                string.Equals(user.Pseudonyme, normalizedIdentifier, StringComparison.OrdinalIgnoreCase) ||
                string.Equals(user.Email, normalizedIdentifier, StringComparison.OrdinalIgnoreCase));

            if (account is null || account.Statut != StatutCompte.Actif)
            {
                return null;
            }

            var result = _passwordHasher.VerifyHashedPassword(account, account.MotDePasseHash, password);
            if (result == PasswordVerificationResult.Failed)
            {
                return null;
            }

            if (result == PasswordVerificationResult.SuccessRehashNeeded)
            {
                account.MotDePasseHash = _passwordHasher.HashPassword(account, password);
            }

            return account;
        }
    }

    public Utilisateur? FindById(int userId)
    {
        lock (_sync)
        {
            return _accounts.FirstOrDefault(user => user.Id == userId);
        }
    }

    public AccountRegistrationResult Register(string pseudonyme, string email, string password)
    {
        var normalizedPseudonyme = pseudonyme.Trim();
        var normalizedEmail = email.Trim();

        lock (_sync)
        {
            if (_accounts.Any(account =>
                    string.Equals(account.Pseudonyme, normalizedPseudonyme, StringComparison.OrdinalIgnoreCase)))
            {
                return AccountRegistrationResult.PseudonymeAlreadyExists;
            }

            if (_accounts.Any(account =>
                    string.Equals(account.Email, normalizedEmail, StringComparison.OrdinalIgnoreCase)))
            {
                return AccountRegistrationResult.EmailAlreadyExists;
            }

            var account = new Utilisateur
            {
                Id = _accounts.Max(user => user.Id) + 1,
                Pseudonyme = normalizedPseudonyme,
                Email = normalizedEmail,
                MotDePasseHash = string.Empty,
                Statut = StatutCompte.EnAttente,
                Role = RoleUtilisateur.Membre
            };
            account.MotDePasseHash = _passwordHasher.HashPassword(account, password);
            _accounts.Add(account);

            return AccountRegistrationResult.Created;
        }
    }

    public IReadOnlyList<Utilisateur> GetPendingAccounts()
    {
        lock (_sync)
        {
            return _accounts
                .Where(account => account.Statut == StatutCompte.EnAttente)
                .OrderBy(account => account.DateInscription)
                .ToArray();
        }
    }

    public bool ApprovePendingAccount(int userId)
    {
        lock (_sync)
        {
            var account = _accounts.FirstOrDefault(user =>
                user.Id == userId && user.Statut == StatutCompte.EnAttente);
            if (account is null)
            {
                return false;
            }

            account.Statut = StatutCompte.Actif;
            account.DateValidation = DateTime.UtcNow;
            return true;
        }
    }

    public bool RejectPendingAccount(int userId)
    {
        lock (_sync)
        {
            var account = _accounts.FirstOrDefault(user =>
                user.Id == userId && user.Statut == StatutCompte.EnAttente);
            if (account is null)
            {
                return false;
            }

            account.Statut = StatutCompte.Refuse;
            return true;
        }
    }

    public IReadOnlyList<Utilisateur> GetAllAccounts()
    {
        lock (_sync)
        {
            return _accounts
                .OrderBy(account => account.Pseudonyme)
                .ToArray();
        }
    }

    public IReadOnlyList<Utilisateur> GetAllActiveAccounts()
    {
        lock (_sync)
        {
            return _accounts
                .Where(account => account.Statut == StatutCompte.Actif)
                .ToArray();
        }
    }

    public bool UpdateProfile(int userId, string? avatarUrl, string? signature)
    {
        lock (_sync)
        {
            var account = _accounts.FirstOrDefault(user =>
                user.Id == userId && user.Statut == StatutCompte.Actif);
            if (account is null)
            {
                return false;
            }

            account.CheminAvatar = string.IsNullOrWhiteSpace(avatarUrl) ? null : avatarUrl.Trim();
            account.Signature = string.IsNullOrWhiteSpace(signature) ? null : signature.Trim();
            return true;
        }
    }

    public PasswordChangeResult ChangePassword(
        int userId,
        string currentPassword,
        string newPassword)
    {
        lock (_sync)
        {
            var account = _accounts.FirstOrDefault(user =>
                user.Id == userId && user.Statut == StatutCompte.Actif);
            if (account is null)
            {
                return PasswordChangeResult.AccountNotFound;
            }

            var verification = _passwordHasher.VerifyHashedPassword(
                account,
                account.MotDePasseHash,
                currentPassword);
            if (verification == PasswordVerificationResult.Failed)
            {
                return PasswordChangeResult.InvalidCurrentPassword;
            }

            account.MotDePasseHash = _passwordHasher.HashPassword(account, newPassword);
            return PasswordChangeResult.Updated;
        }
    }

    public AccountManagementResult ChangeRole(
        int userId,
        RoleUtilisateur role,
        int actingModeratorId)
    {
        if (!Enum.IsDefined(role))
        {
            return AccountManagementResult.InvalidRole;
        }

        lock (_sync)
        {
            var account = _accounts.FirstOrDefault(user => user.Id == userId);
            if (account is null)
            {
                return AccountManagementResult.NotFound;
            }

            if (account.Statut is not (StatutCompte.Actif or StatutCompte.Suspendu))
            {
                return AccountManagementResult.InvalidStatus;
            }

            if (account.Role == role)
            {
                return AccountManagementResult.Updated;
            }

            if (account.Id == actingModeratorId)
            {
                return AccountManagementResult.SelfManagementNotAllowed;
            }

            if (account.Statut == StatutCompte.Actif &&
                account.Role == RoleUtilisateur.Moderateur &&
                role != RoleUtilisateur.Moderateur &&
                IsLastActiveModerator())
            {
                return AccountManagementResult.LastModerator;
            }

            account.Role = role;
            return AccountManagementResult.Updated;
        }
    }

    public AccountManagementResult SuspendAccount(int userId, int actingModeratorId)
    {
        lock (_sync)
        {
            var account = _accounts.FirstOrDefault(user => user.Id == userId);
            if (account is null)
            {
                return AccountManagementResult.NotFound;
            }

            if (account.Statut != StatutCompte.Actif)
            {
                return AccountManagementResult.InvalidStatus;
            }

            if (account.Id == actingModeratorId)
            {
                return AccountManagementResult.SelfManagementNotAllowed;
            }

            if (account.Role == RoleUtilisateur.Moderateur && IsLastActiveModerator())
            {
                return AccountManagementResult.LastModerator;
            }

            account.Statut = StatutCompte.Suspendu;
            return AccountManagementResult.Updated;
        }
    }

    public AccountManagementResult ReactivateAccount(int userId)
    {
        lock (_sync)
        {
            var account = _accounts.FirstOrDefault(user =>
                user.Id == userId && user.Statut == StatutCompte.Suspendu);
            if (account is null)
            {
                return AccountManagementResult.NotFound;
            }

            account.Statut = StatutCompte.Actif;
            return AccountManagementResult.Updated;
        }
    }

    private bool IsLastActiveModerator()
    {
        return _accounts.Count(account =>
            account.Statut == StatutCompte.Actif &&
            account.Role == RoleUtilisateur.Moderateur) <= 1;
    }

    private void EnsureDemoAccount(
        int id,
        string pseudonyme,
        string email,
        string password,
        RoleUtilisateur role)
    {
        if (_accounts.Any(account =>
                string.Equals(account.Pseudonyme, pseudonyme, StringComparison.OrdinalIgnoreCase) ||
                string.Equals(account.Email, email, StringComparison.OrdinalIgnoreCase)))
        {
            return;
        }

        var account = new Utilisateur
        {
            Id = id,
            Pseudonyme = pseudonyme,
            Email = email,
            MotDePasseHash = string.Empty,
            Statut = StatutCompte.Actif,
            Role = role,
            DateValidation = DateTime.UtcNow
        };
        account.MotDePasseHash = _passwordHasher.HashPassword(account, password);
        _accounts.Add(account);
    }
}
