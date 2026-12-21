using WebApplication2.Contexts;
using WebApplication2.Repos.Interfaces;

namespace WebApplication2.Repos.Classes
{
    public class MemberRepository : IMemberRepository
    {
        private readonly GymDbContext _gymDbContext;

        public MemberRepository(GymDbContext gymDbContext)
        {
            _gymDbContext = gymDbContext;
        }
    }
}
