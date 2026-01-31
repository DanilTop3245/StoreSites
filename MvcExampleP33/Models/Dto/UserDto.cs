using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace MvcExampleP33.Models.Dto;

public class UserDto
{
    public int Id { get; set; }

    [EmailAddress]
    public string Email { get; set; }

    [DataType(DataType.Password)]
    public string Password { get; set; }

    [Required(ErrorMessage = "Новый пароль обязателен")]
    [DataType(DataType.Password)]
    [MinLength(6, ErrorMessage = "Пароль должен содержать минимум 6 символов")]
    public string NewPassword { get; set; }

    [DataType(DataType.Password)]
    [Compare(nameof(NewPassword), ErrorMessage = "Пароли не совпадают")]
    public string ConfirmNewPassword { get; set; }

    public List<string> Roles { get; set; } = new List<string>();
}
