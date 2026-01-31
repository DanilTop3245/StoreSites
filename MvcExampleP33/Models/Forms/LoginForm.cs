using System.ComponentModel.DataAnnotations;

namespace MvcExampleP33.Models.Forms
{
    public class LoginForm
    {
        [Required]
        [Display(Name = "Email или логин")]
        public string Login { get; set; } = "";

        [Required]
        [DataType(DataType.Password)]
        [Display(Name = "Пароль")]
        public string Password { get; set; } = "";

        [Display(Name = "Запомнить меня")]
        public bool RememberMe { get; set; } = false;
    }
}