using System.ComponentModel.DataAnnotations;

namespace IdentityProvider.Web.Models.Account;

public sealed class ChangePasswordViewModel
{
    [Required(ErrorMessage = "Текущий пароль обязателен")]
    [DataType(DataType.Password)]
    [Display(Name = "Текущий пароль")]
    public string CurrentPassword { get; set; } = string.Empty;

    [Required(ErrorMessage = "Новый пароль обязателен")]
    [StringLength(100, MinimumLength = 8, ErrorMessage = "Новый пароль должен содержать минимум 8 символов")]
    [DataType(DataType.Password)]
    [Display(Name = "Новый пароль")]
    public string NewPassword { get; set; } = string.Empty;

    [Required(ErrorMessage = "Подтверждение нового пароля обязательно")]
    [DataType(DataType.Password)]
    [Display(Name = "Подтверждение нового пароля")]
    [Compare(nameof(NewPassword), ErrorMessage = "Новые пароли не совпадают")]
    public string ConfirmNewPassword { get; set; } = string.Empty;
}
