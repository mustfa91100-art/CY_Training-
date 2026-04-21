using System.ComponentModel.DataAnnotations;

namespace CY_Training.ViewModels
{
    public class RegisterVM
    {
        [Required(ErrorMessage = "الاسم مطلوب")]
        public string? Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "الإيميل مطلوب")]
        [EmailAddress(ErrorMessage = "صيغة الإيميل غير صحيحة")]
        public string? Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "كلمة السر مطلوبة")]
        [DataType(DataType.Password)]
        [StringLength(100, MinimumLength = 8, ErrorMessage = "يجب أن تكون 8 أحرف على الأقل")]
        public string Password { get; set; } = string.Empty;

        [Compare("Password", ErrorMessage = "كلمات السر غير متطابقة")]
        [Display(Name = "Confirm Password")]
        [DataType(DataType.Password)]
        public string? ConfirmPassword { get; set; } = string.Empty;
    }
}