using System.ComponentModel.DataAnnotations;

namespace CY_Training.ViewModels
{
    public class LoginVM
    {
        [Required(ErrorMessage = "الإيميل مطلوب")]
        [EmailAddress]
        public string? Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "كلمة السر مطلوبة")]
        [DataType(DataType.Password)]
        public string?  Password { get; set; } = string.Empty;

        [Display(Name = "Remember Me")]
        public bool RememberMe { get; set; }
    }
}