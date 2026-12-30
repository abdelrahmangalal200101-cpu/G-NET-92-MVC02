using System.ComponentModel.DataAnnotations;
using WebApplication2.Enums;

namespace WebApplication2.ViewModels.Trainer
{
    public class AddTrainerViewModel
    {
        [Required(ErrorMessage = "Full name is required.")]
        [StringLength(150, MinimumLength = 2, ErrorMessage = "Full name must be between 2 and 150 characters.")]
        [Display(Name = "Full name")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Enter a valid email address.")]
        [StringLength(256)]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Phone is required.")]
        [Phone(ErrorMessage = "Enter a valid phone number.")]
        [RegularExpression(@"^01[0-2,5]{1}[0-9]{8}$", ErrorMessage = "Enter a valid Egyptian mobile number (01xxxxxxxxx).")]
        public string Phone { get; set; } = string.Empty;

        [Required(ErrorMessage = "Date of birth is required.")]
        [DataType(DataType.Date)]
        [Display(Name = "Date of Birth")]
        public DateOnly DateOfBirth { get; set; } 

        [Required(ErrorMessage = "Gender is required.")]
        public Gender Gender { get; set; }

        [EnumDataType(typeof(Specialities), ErrorMessage = "Choose a valid specialty.")]
        public Specialities Specialities { get; set; }

        [Required(ErrorMessage = "Building number is required.")]
        [Range(1, 9000, ErrorMessage = "Building number must be between 1 and 9000.")]
        [Display(Name = "Building Number")]
        public int BuildingNumber { get; set; }

        [Required(ErrorMessage = "Street is required.")]
        [RegularExpression(@"^[A-Za-z0-9\u0600-\u06FF\s]+$", ErrorMessage = "Letters, numbers and spaces only.")]
        [StringLength(150)]
        public string Street { get; set; } = string.Empty;

        [Required(ErrorMessage = "City is required.")]
        [RegularExpression(@"^[A-Za-z0-9\u0600-\u06FF\s]+$", ErrorMessage = "Letters, numbers and spaces only.")]
        [StringLength(100)]
        public string City { get; set; } = string.Empty;
    }
}
