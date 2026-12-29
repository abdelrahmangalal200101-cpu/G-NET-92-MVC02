using WebApplication2.Contexts;
using WebApplication2.Enteties;
using WebApplication2.Repos.Interfaces;

namespace WebApplication2.Repos.Classes
{
    public class TrainerRepository : GenericRepo<Trainer> , ITrainerRepository
    {
        private readonly GymDbContext _gymDbContext;

        public TrainerRepository(GymDbContext gymDbContext) : base(gymDbContext)
        {
            _gymDbContext = gymDbContext;
        }
    }
}
