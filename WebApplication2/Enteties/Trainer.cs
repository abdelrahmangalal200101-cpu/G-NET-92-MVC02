using WebApplication2.Enums;
using static System.Collections.Specialized.BitVector32;

namespace WebApplication2.Enteties
{
    public class Trainer : GymUser
    {
        public DateOnly HireDate { get; set; } 
        public Specialities Specialities { get; set; }
        public ICollection<Session> TrainerSessions { get; set; } = new HashSet<Session>();
    }
}
