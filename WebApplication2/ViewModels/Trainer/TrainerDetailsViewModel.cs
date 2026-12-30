using WebApplication2.Enums;

namespace WebApplication2.ViewModels.Trainer
{
    public class TrainerDetailsViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public Gender Gender { get; set; }
        public DateOnly Date { get; set; }         
        public string Address { get; set; } = string.Empty;
        public Specialities Specialities { get; set; }
        public DateOnly HireDate { get; set; }
    }
}
