using System.ComponentModel.DataAnnotations;

namespace ForumMVC.Models.ViewModels;

public sealed class RegisterViewModel
{
    [Required(ErrorMessage = "Le pseudonyme est obligatoire.")]
    [StringLength(30, MinimumLength = 3, ErrorMessage = "Le pseudonyme doit contenir entre 3 et 30 caractères.")]
    [Display(Name = "Pseudonyme")]
    public string Pseudonyme { get; set; } = string.Empty;

    [Required(ErrorMessage = "L’adresse e-mail est obligatoire.")]
    [EmailAddress(ErrorMessage = "Saisissez une adresse e-mail valide.")]
    [StringLength(254)]
    [Display(Name = "Adresse e-mail")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Le mot de passe est obligatoire.")]
    [StringLength(128, MinimumLength = 8, ErrorMessage = "Le mot de passe doit contenir entre 8 et 128 caractères.")]
    [DataType(DataType.Password)]
    [Display(Name = "Mot de passe")]
    public string Password { get; set; } = string.Empty;

    [Required(ErrorMessage = "Confirmez votre mot de passe.")]
    [Compare(nameof(Password), ErrorMessage = "Les mots de passe ne correspondent pas.")]
    [DataType(DataType.Password)]
    [Display(Name = "Confirmer le mot de passe")]
    public string ConfirmPassword { get; set; } = string.Empty;
}
