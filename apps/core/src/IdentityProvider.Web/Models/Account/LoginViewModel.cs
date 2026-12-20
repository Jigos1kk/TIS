using System.ComponentModel.DataAnnotations;

namespace IdentityProvider.Web.Models.Account;

public sealed class LoginViewModel
{
    [Required(ErrorMessage = "Email обязателен для заполнения")]
    [Display(Name = "Email")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Пароль обязателен")]
    [DataType(DataType.Password)]
    [Display(Name = "Пароль")]
    public string Password { get; set; } = string.Empty;

    [Display(Name = "Запомнить меня")]
    public bool RememberMe { get; set; }

    public string? ReturnUrl { get; set; }
}
