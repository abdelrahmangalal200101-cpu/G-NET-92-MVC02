using WebApplication2.Contexts;
using WebApplication2.Enteties;
using WebApplication2.Repos.Interfaces;

namespace WebApplication2.Repos.Classes
{
    public class SessionRepository : GenericRepo<Session> , ISessionRepository
    {
        private readonly GymDbContext _gymDbContext;

        public SessionRepository(GymDbContext gymDbContext) : base(gymDbContext)
        {
            _gymDbContext = gymDbContext;
        }
    }
}
