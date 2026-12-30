using System.ComponentModel.DataAnnotations;
using WebApplication2.Enums;

namespace WebApplication2.ViewModels.Trainer
{
    public class TrainerToUpdateViewModel
    {
        public string Name { get; set; } = string.Empty;

        [Required, EmailAddress, StringLength(100)]
        public string Email { get; set; } = string.Empty;

        [Required]
        [RegularExpression(@"^01[0125][0-9]{8}$", ErrorMessage = "Enter a valid Egyptian mobile number.")]
        public string Phone { get; set; } = string.Empty;

        [Required]
        [EnumDataType(typeof(Specialities))]
        public Specialities Specialities { get; set; }

        [Range(1, 9000)]
        [Display(Name = "Building Number")]
        public int BuildingNumber { get; set; }

        [Required, StringLength(150)]
        [RegularExpression(@"^[A-Za-z0-9\u0600-\u06FF\s]+$", ErrorMessage = "Letters, numbers and spaces only.")]
        public string Street { get; set; } = string.Empty;

        [Required, StringLength(100)]
        [RegularExpression(@"^[A-Za-z0-9\u0600-\u06FF\s]+$", ErrorMessage = "Letters, numbers and spaces only.")]
        public string City { get; set; } = string.Empty;
    }
}
