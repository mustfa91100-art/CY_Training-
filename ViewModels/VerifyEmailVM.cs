using System.ComponentModel.DataAnnotations;

namespace CY_Training.ViewModels
{
    public class VerifyEmailVM
    {
        [Required(ErrorMessage = "الإيميل مطلوب لاستعادة الحساب")]
        [EmailAddress(ErrorMessage = "يرجى إدخال إيميل صحيح")]
        public string? Email { get; set; }
    }
}