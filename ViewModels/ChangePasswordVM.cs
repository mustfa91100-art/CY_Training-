using System.ComponentModel.DataAnnotations;

namespace CY_Training.ViewModels
{
    public class ChangePasswordVM
    {
        [Required]
        [EmailAddress]
        public string? Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "كلمة السر الجديدة مطلوبة")]
        [DataType(DataType.Password)]
        [StringLength(100, MinimumLength = 8, ErrorMessage = "يجب أن تكون 8 أحرف على الأقل")]
        public string? NewPassword { get; set; } = string.Empty;

        [Compare("NewPassword", ErrorMessage = "كلمات السر غير متطابقة")]
        [DataType(DataType.Password)]
        [Display(Name = "Confirm New Password")]
        public string? ConfirmNewPassword { get; set; } = string.Empty;
    }
}