using System.ComponentModel.DataAnnotations;

namespace ForumMVC.Models.ViewModels;

public sealed class LoginViewModel
{
    [Required(ErrorMessage = "Saisissez votre pseudonyme ou votre adresse e-mail.")]
    [Display(Name = "Pseudonyme ou adresse e-mail")]
    public string Identifier { get; set; } = string.Empty;

    [Required(ErrorMessage = "Saisissez votre mot de passe.")]
    [DataType(DataType.Password)]
    [Display(Name = "Mot de passe")]
    public string Password { get; set; } = string.Empty;

    public string? ReturnUrl { get; set; }
}
