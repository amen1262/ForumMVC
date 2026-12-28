using System.ComponentModel.DataAnnotations;

namespace ForumMVC.Models.ViewModels;

public sealed record ProfilePageViewModel(
    ProfileViewModel Profile,
    ChangePasswordViewModel PasswordForm);

public sealed record ProfileViewModel(
    string Pseudonyme,
    string Email,
    DateTime DateInscription,
    string? AvatarUrl,
    string? Signature);

public sealed class ProfileUpdateViewModel
{
    [StringLength(2048, ErrorMessage = "L’adresse de l’avatar est trop longue.")]
    public string? AvatarUrl { get; set; }

    [StringLength(500, ErrorMessage = "La signature ne peut pas dépasser 500 caractères.")]
    public string? Signature { get; set; }
}

public sealed class ChangePasswordViewModel
{
    [Required(ErrorMessage = "Saisissez votre mot de passe actuel.")]
    [DataType(DataType.Password)]
    public string CurrentPassword { get; set; } = string.Empty;

    [Required(ErrorMessage = "Saisissez un nouveau mot de passe.")]
    [StringLength(128, MinimumLength = 8, ErrorMessage = "Le mot de passe doit contenir entre 8 et 128 caractères.")]
    [DataType(DataType.Password)]
    public string NewPassword { get; set; } = string.Empty;

    [Required(ErrorMessage = "Confirmez votre nouveau mot de passe.")]
    [Compare(nameof(NewPassword), ErrorMessage = "Les mots de passe ne correspondent pas.")]
    [DataType(DataType.Password)]
    public string ConfirmPassword { get; set; } = string.Empty;
}
