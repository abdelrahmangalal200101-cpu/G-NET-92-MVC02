using WebApplication2.Enums;

namespace WebApplication2.ViewModels.Trainers
{
    public class TrainerIndexViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public Specialities Specialities { get; set; }
    }
}