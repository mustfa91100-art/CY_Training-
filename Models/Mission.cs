using System;
using System.ComponentModel.DataAnnotations;

namespace CY_Training.Models
{
    public class Mission
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Mission Title is required")]
        [StringLength(100)]
        // إضافة القيمة الافتراضية لحل التحذير
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Mission Description is required")]
        // إضافة القيمة الافتراضية لحل التحذير
        public string Description { get; set; } = string.Empty;

        [Required]
        // إضافة القيمة الافتراضية لحل التحذير
        public string Difficulty { get; set; } = string.Empty;

        public int Points { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public bool IsActive { get; set; } = true;
     
        public string? TargetUrl { get; set; }  
        public string? Hint { get; set; }       
        public string CorrectFlag { get; set; } = "CYBER{HACKED}";
    }
}