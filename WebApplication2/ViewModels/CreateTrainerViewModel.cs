using System.ComponentModel.DataAnnotations;
using WebApplication2.Enums;

namespace WebApplication2.ViewModels.Trainers
{
    public class CreateTrainerViewModel
    {
        [Required, StringLength(50, MinimumLength = 2)]
        public string Name { get; set; } = string.Empty;

        [Required, EmailAddress, StringLength(100)]
        public string Email { get; set; } = string.Empty;

        [Required, RegularExpression(@"^01[0125]\d{8}$", ErrorMessage = "Invalid phone")]
        public string Phone { get; set; } = string.Empty;

        [Required] public DateOnly? DateOfBirth { get; set; }
        [Required] public DateOnly? HireDate { get; set; }
        [Required] public Gender? Gender { get; set; }
        [Required] public Specialities? Specialities { get; set; }
        [Required] public string Street { get; set; } = string.Empty;
        [Required] public string City { get; set; } = string.Empty;
        [Range(1, 10000)] public int BuildingNumber { get; set; }
    }
}